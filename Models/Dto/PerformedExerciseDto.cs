using System.ComponentModel.DataAnnotations;

namespace BeFit.Models.Dto
{
    // Dane z formularza ćwiczenia - użytkownika ustawia kontroler
    public class PerformedExerciseDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Wybierz sesję treningową.")]
        [Display(Name = "Sesja treningowa")]
        public int TrainingSessionId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Wybierz typ ćwiczenia.")]
        [Display(Name = "Typ ćwiczenia")]
        public int ExerciseTypeId { get; set; }

        [Required(ErrorMessage = "Podaj obciążenie.")]
        [Range(0.0, 1000.0, ErrorMessage = "Obciążenie musi być w zakresie od {1} do {2} kg.")]
        [Display(Name = "Obciążenie (kg)")]
        public double Weight { get; set; }

        [Required(ErrorMessage = "Podaj liczbę serii.")]
        [Range(1, 100, ErrorMessage = "Liczba serii musi być w zakresie od {1} do {2}.")]
        [Display(Name = "Liczba serii")]
        public int Sets { get; set; }

        [Required(ErrorMessage = "Podaj liczbę powtórzeń.")]
        [Range(1, 1000, ErrorMessage = "Liczba powtórzeń musi być w zakresie od {1} do {2}.")]
        [Display(Name = "Powtórzenia w serii")]
        public int RepsPerSet { get; set; }
    }
}
