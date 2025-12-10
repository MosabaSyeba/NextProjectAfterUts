using System.ComponentModel.DataAnnotations;

namespace NextProjectAfterUTS.Shared.DTOs
{
    public class TrainerCreateUpdateDto
    {
        [Required(ErrorMessage = "Nama Trainer wajib diisi.")]
        [MaxLength(100, ErrorMessage = "Nama tidak boleh lebih dari 100 karakter.")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Keahlian Trainer wajib diisi.")]
        public string Skill { get; set; } = string.Empty;
        [Required(ErrorMessage = "Email Trainer wajib diisi.")]
        [EmailAddress(ErrorMessage = "Format Email tidak valid.")]
        public string Email { get; set; } = string.Empty;
        public string? PhotoUrl { get; set; }
        public TrainerCreateUpdateDto() { }
    }
}
