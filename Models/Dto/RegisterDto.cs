using System.ComponentModel.DataAnnotations;

namespace BeFit.Models.Dto
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Podaj adres e-mail.")]
        [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail.")]
        [StringLength(100, ErrorMessage = "E-mail może mieć najwyżej {1} znaków.")]
        [Display(Name = "E-mail")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Podaj hasło.")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Hasło musi mieć od {2} do {1} znaków.")]
        [DataType(DataType.Password)]
        [Display(Name = "Hasło")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Powtórz hasło.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Hasła muszą być takie same.")]
        [Display(Name = "Powtórz hasło")]
        public string ConfirmPassword { get; set; }
    }
}
