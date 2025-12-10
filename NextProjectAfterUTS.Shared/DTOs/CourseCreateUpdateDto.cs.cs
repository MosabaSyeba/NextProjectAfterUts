using System.ComponentModel.DataAnnotations;

namespace NextProjectAfterUTS.Shared.DTOs
{
    public class CourseCreateUpdateDto
    {
        [Required(ErrorMessage = "Judul course wajib diisi.")]
        [StringLength(100, ErrorMessage = "Judul tidak boleh melebihi 100 karakter.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Deskripsi course wajib diisi.")]
        [StringLength(500, ErrorMessage = "Deskripsi tidak boleh melebihi 500 karakter.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Durasi wajib diisi.")]
        [Range(1, 1000, ErrorMessage = "Durasi harus antara 1 sampai 1000 jam.")]
        public int DurationHours { get; set; }

        [Required(ErrorMessage = "Harga wajib diisi.")]
        [Range(0.01, 1000000000.0, ErrorMessage = "Harga harus lebih besar dari nol.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Trainer wajib dipilih.")]
        public int TrainerId { get; set; }
    }
}
