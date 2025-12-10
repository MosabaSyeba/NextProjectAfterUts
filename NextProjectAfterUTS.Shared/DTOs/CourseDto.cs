using System.Text.Json.Serialization;

namespace NextProjectAfterUTS.Shared.DTOs
{
    public class CourseDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        // PENTING: Jika API mengirim 'durationHours', ini akan cocok.
        [JsonPropertyName("durationHours")]
        public int DurationHours { get; set; }

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        // Informasi Trainer yang digabungkan
        [JsonPropertyName("trainerId")]
        public int TrainerId { get; set; }

        [JsonPropertyName("trainerName")]
        public string TrainerName { get; set; } = string.Empty;

        [JsonPropertyName("trainerSkill")]
        public string TrainerSkill { get; set; } = string.Empty;
    }
}
