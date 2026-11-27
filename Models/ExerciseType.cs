using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa ćwiczenia jest wymagana.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Nazwa musi mieć od {2} do {1} znaków.")]
        [RegularExpression(@"^[A-Za-zĄąĆćĘęŁłŃńÓóŚśŹźŻż0-9 \-()]+$",
            ErrorMessage = "Nazwa może zawierać tylko litery, cyfry, spacje, myślniki i nawiasy.")]
        [Display(Name = "Nazwa ćwiczenia")]
        public string Name { get; set; }
    }
}
