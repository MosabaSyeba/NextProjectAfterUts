using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace NextProjectAfterUTS.Shared.Models
{
    public class Trainer
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nama Trainer wajib diisi.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Keahlian Trainer wajib diisi.")]
        public string Skill { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email Trainer wajib diisi.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? PhotoUrl { get; set; }

        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
