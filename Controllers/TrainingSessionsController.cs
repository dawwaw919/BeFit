using System.Security.Claims;
using BeFit.Data;
using BeFit.Models;
using BeFit.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers
{
    // Tylko dla zalogowanych, każda akcja działa wyłącznie na sesjach zalogowanego użytkownika
    [Authorize]
    public class TrainingSessionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrainingSessionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // Zwraca sesję o danym Id, ale tylko jeśli należy do zalogowanego użytkownika
        private async Task<TrainingSession> FindMySession(int id)
        {
            string userId = GetUserId();
            return await _context.TrainingSessions
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
        }

        public async Task<IActionResult> Index()
        {
            string userId = GetUserId();
            var sessions = await _context.TrainingSessions
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.StartTime)
                .ToListAsync();
            return View(sessions);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await FindMySession(id.Value);
            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        public IActionResult Create()
        {
            DateTime now = DateTime.Now;
            DateTime start = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);

            var dto = new TrainingSessionDto();
            dto.StartTime = start;
            dto.EndTime = start.AddHours(1);
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrainingSessionDto dto)
        {
            if (ModelState.IsValid)
            {
                var session = new TrainingSession();
                session.UserId = GetUserId();
                session.StartTime = dto.StartTime;
                session.EndTime = dto.EndTime;

                _context.Add(session);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(dto);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await FindMySession(id.Value);
            if (session == null)
            {
                return NotFound();
            }

            var dto = new TrainingSessionDto();
            dto.StartTime = session.StartTime;
            dto.EndTime = session.EndTime;

            ViewBag.Id = session.Id;
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TrainingSessionDto dto)
        {
            var session = await FindMySession(id);
            if (session == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                session.StartTime = dto.StartTime;
                session.EndTime = dto.EndTime;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Id = id;
            return View(dto);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var session = await FindMySession(id.Value);
            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var session = await FindMySession(id);
            if (session == null)
            {
                return NotFound();
            }

            _context.TrainingSessions.Remove(session);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
