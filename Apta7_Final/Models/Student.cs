using System.ComponentModel.DataAnnotations;

namespace Apta7_Final.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Аты міндетті")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Тегі міндетті")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Мамандығы міндетті")]
        public string Specialty { get; set; } = string.Empty;

        public string? ProfileImagePath { get; set; }
    }
}