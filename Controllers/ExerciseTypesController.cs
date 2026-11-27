using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers
{
    // Lista i szczegóły dla wszystkich, tworzenie/edycja/usuwanie tylko dla roli Admin
    public class ExerciseTypesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExerciseTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var types = await _context.ExerciseTypes.OrderBy(t => t.Name).ToListAsync();
            return View(types);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var type = await _context.ExerciseTypes.FirstOrDefaultAsync(t => t.Id == id);
            if (type == null)
            {
                return NotFound();
            }

            return View(type);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Name")] ExerciseType exerciseType)
        {
            if (ModelState.IsValid)
            {
                bool exists = await _context.ExerciseTypes.AnyAsync(t => t.Name == exerciseType.Name);
                if (exists)
                {
                    ModelState.AddModelError("Name", "Ćwiczenie o takiej nazwie już istnieje.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Add(exerciseType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(exerciseType);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var type = await _context.ExerciseTypes.FindAsync(id);
            if (type == null)
            {
                return NotFound();
            }

            return View(type);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Name")] ExerciseType input)
        {
            var type = await _context.ExerciseTypes.FindAsync(id);
            if (type == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                bool exists = await _context.ExerciseTypes.AnyAsync(t => t.Name == input.Name && t.Id != id);
                if (exists)
                {
                    ModelState.AddModelError("Name", "Ćwiczenie o takiej nazwie już istnieje.");
                }
            }

            if (ModelState.IsValid)
            {
                type.Name = input.Name;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            input.Id = id;
            return View(input);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var type = await _context.ExerciseTypes.FirstOrDefaultAsync(t => t.Id == id);
            if (type == null)
            {
                return NotFound();
            }

            return View(type);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var type = await _context.ExerciseTypes.FindAsync(id);
            if (type == null)
            {
                return NotFound();
            }

            // Typu użytego w wykonanych ćwiczeniach nie usuwamy
            bool used = await _context.PerformedExercises.AnyAsync(p => p.ExerciseTypeId == id);
            if (used)
            {
                TempData["Error"] = "Nie można usunąć tego typu ćwiczenia, bo jest już używany w wykonanych ćwiczeniach.";
                return RedirectToAction(nameof(Index));
            }

            _context.ExerciseTypes.Remove(type);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
