using System.ComponentModel.DataAnnotations;

namespace Apta7_Final.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email міндетті")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Құпиясөз міндетті")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Мені есте сақта")]
        public bool RememberMe { get; set; }
    }
}