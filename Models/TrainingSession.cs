using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class TrainingSession : IValidatableObject
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        [Required(ErrorMessage = "Podaj datę i godzinę rozpoczęcia.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Początek treningu")]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "Podaj datę i godzinę zakończenia.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Koniec treningu")]
        public DateTime EndTime { get; set; }

        public List<PerformedExercise> PerformedExercises { get; set; } = new List<PerformedExercise>();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartTime.Year < 2000)
            {
                yield return new ValidationResult("Data rozpoczęcia jest nieprawidłowa.", new[] { nameof(StartTime) });
            }
            if (EndTime <= StartTime)
            {
                yield return new ValidationResult("Koniec treningu musi być późniejszy niż jego początek.", new[] { nameof(EndTime) });
            }
        }
    }
}
