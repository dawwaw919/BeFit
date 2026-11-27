using System.Security.Claims;
using BeFit.Data;
using BeFit.Models;
using BeFit.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers
{
    // Tylko dla zalogowanych, użytkownik widzi i zmienia wyłącznie swoje ćwiczenia
    [Authorize]
    public class PerformedExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PerformedExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // Zwraca ćwiczenie o danym Id, ale tylko jeśli należy do zalogowanego użytkownika
        private async Task<PerformedExercise> FindMyExercise(int id)
        {
            string userId = GetUserId();
            return await _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
        }

        // Lista sesji zawiera tylko sesje zalogowanego użytkownika
        private async Task FillLists(int selectedSessionId, int selectedTypeId)
        {
            string userId = GetUserId();

            var sessions = await _context.TrainingSessions
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.StartTime)
                .ToListAsync();

            var sessionItems = sessions
                .Select(s => new
                {
                    Id = s.Id,
                    Text = s.StartTime.ToString("yyyy-MM-dd HH:mm") + " - " + s.EndTime.ToString("HH:mm")
                })
                .ToList();

            var types = await _context.ExerciseTypes.OrderBy(t => t.Name).ToListAsync();

            ViewData["TrainingSessionId"] = new SelectList(sessionItems, "Id", "Text", selectedSessionId);
            ViewData["ExerciseTypeId"] = new SelectList(types, "Id", "Name", selectedTypeId);
            ViewBag.NoSessions = sessions.Count == 0;
        }

        // Sprawdza, czy wybrana sesja należy do użytkownika i czy typ ćwiczenia istnieje
        private async Task CheckChoices(PerformedExerciseDto dto)
        {
            string userId = GetUserId();

            if (dto.TrainingSessionId > 0)
            {
                bool sessionOk = await _context.TrainingSessions
                    .AnyAsync(s => s.Id == dto.TrainingSessionId && s.UserId == userId);
                if (!sessionOk)
                {
                    ModelState.AddModelError("TrainingSessionId", "Wybrana sesja jest niedostępna.");
                }
            }

            if (dto.ExerciseTypeId > 0)
            {
                bool typeOk = await _context.ExerciseTypes.AnyAsync(t => t.Id == dto.ExerciseTypeId);
                if (!typeOk)
                {
                    ModelState.AddModelError("ExerciseTypeId", "Wybrany typ ćwiczenia nie istnieje.");
                }
            }
        }

        public async Task<IActionResult> Index()
        {
            string userId = GetUserId();
            var list = await _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.TrainingSession.StartTime)
                .ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exercise = await FindMyExercise(id.Value);
            if (exercise == null)
            {
                return NotFound();
            }

            return View(exercise);
        }

        public async Task<IActionResult> Create()
        {
            await FillLists(0, 0);
            return View(new PerformedExerciseDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PerformedExerciseDto dto)
        {
            await CheckChoices(dto);

            if (ModelState.IsValid)
            {
                var exercise = new PerformedExercise();
                exercise.UserId = GetUserId();
                exercise.TrainingSessionId = dto.TrainingSessionId;
                exercise.ExerciseTypeId = dto.ExerciseTypeId;
                exercise.Weight = dto.Weight;
                exercise.Sets = dto.Sets;
                exercise.RepsPerSet = dto.RepsPerSet;

                _context.Add(exercise);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await FillLists(dto.TrainingSessionId, dto.ExerciseTypeId);
            return View(dto);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exercise = await FindMyExercise(id.Value);
            if (exercise == null)
            {
                return NotFound();
            }

            var dto = new PerformedExerciseDto();
            dto.TrainingSessionId = exercise.TrainingSessionId;
            dto.ExerciseTypeId = exercise.ExerciseTypeId;
            dto.Weight = exercise.Weight;
            dto.Sets = exercise.Sets;
            dto.RepsPerSet = exercise.RepsPerSet;

            ViewBag.Id = exercise.Id;
            await FillLists(dto.TrainingSessionId, dto.ExerciseTypeId);
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PerformedExerciseDto dto)
        {
            var exercise = await FindMyExercise(id);
            if (exercise == null)
            {
                return NotFound();
            }

            await CheckChoices(dto);

            if (ModelState.IsValid)
            {
                exercise.TrainingSessionId = dto.TrainingSessionId;
                exercise.ExerciseTypeId = dto.ExerciseTypeId;
                exercise.Weight = dto.Weight;
                exercise.Sets = dto.Sets;
                exercise.RepsPerSet = dto.RepsPerSet;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Id = id;
            await FillLists(dto.TrainingSessionId, dto.ExerciseTypeId);
            return View(dto);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exercise = await FindMyExercise(id.Value);
            if (exercise == null)
            {
                return NotFound();
            }

            return View(exercise);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var exercise = await FindMyExercise(id);
            if (exercise == null)
            {
                return NotFound();
            }

            _context.PerformedExercises.Remove(exercise);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
