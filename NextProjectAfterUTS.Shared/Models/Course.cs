using System.ComponentModel.DataAnnotations;
using NextProjectAfterUTS.Shared.Models;

namespace NextProjectAfterUTS.Shared.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationHours { get; set; }
        public decimal Price { get; set; }
        public int TrainerId { get; set; }
        public Trainer? Trainer { get; set; }
    }
}
