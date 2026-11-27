using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    // Model tylko do wyświetlania statystyk - nie ma go w bazie, jest liczony w StatsController
    public class ExerciseStats
    {
        [Display(Name = "Typ ćwiczenia")]
        public string ExerciseName { get; set; }

        [Display(Name = "Liczba wykonań")]
        public int TimesPerformed { get; set; }

        [Display(Name = "Łączna liczba powtórzeń")]
        public int TotalReps { get; set; }

        [Display(Name = "Średnie obciążenie (kg)")]
        public double AverageWeight { get; set; }

        [Display(Name = "Maksymalne obciążenie (kg)")]
        public double MaxWeight { get; set; }
    }
}
