using System.ComponentModel.DataAnnotations;

namespace Apta7_Final.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Email міндетті")]
        [EmailAddress(ErrorMessage = "Email дұрыс емес")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Аты міндетті")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Тегі міндетті")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Құпиясөз міндетті")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Құпиясөз кемінде 8 таңба болуы керек")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Құпиясөздер сәйкес келмейді")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}