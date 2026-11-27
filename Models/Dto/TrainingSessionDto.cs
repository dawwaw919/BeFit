using System.ComponentModel.DataAnnotations;

namespace BeFit.Models.Dto
{
    // Dane z formularza sesji - użytkownika ustawia kontroler
    public class TrainingSessionDto : IValidatableObject
    {
        [Required(ErrorMessage = "Podaj datę i godzinę rozpoczęcia.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Początek treningu")]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "Podaj datę i godzinę zakończenia.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Koniec treningu")]
        public DateTime EndTime { get; set; }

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
            if (EndTime - StartTime > TimeSpan.FromHours(24))
            {
                yield return new ValidationResult("Trening nie może trwać dłużej niż 24 godziny.", new[] { nameof(EndTime) });
            }
        }
    }
}
