using System.Security.Claims;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers
{
    // Statystyki zalogowanego użytkownika z ostatnich czterech tygodni
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            DateTime startDate = DateTime.Now.AddDays(-28);

            var types = await _context.ExerciseTypes.OrderBy(t => t.Name).ToListAsync();

            // Tylko ćwiczenia tego użytkownika z sesji z ostatnich 4 tygodni
            var done = await _context.PerformedExercises
                .Where(p => p.UserId == userId && p.TrainingSession.StartTime >= startDate)
                .ToListAsync();

            var stats = new List<ExerciseStats>();

            foreach (var type in types)
            {
                var rows = done.Where(p => p.ExerciseTypeId == type.Id).ToList();

                var item = new ExerciseStats();
                item.ExerciseName = type.Name;
                item.TimesPerformed = rows.Count;

                if (rows.Count > 0)
                {
                    item.TotalReps = rows.Sum(p => p.Sets * p.RepsPerSet);
                    item.AverageWeight = rows.Average(p => p.Weight);
                    item.MaxWeight = rows.Max(p => p.Weight);
                }

                stats.Add(item);
            }

            return View(stats);
        }
    }
}
