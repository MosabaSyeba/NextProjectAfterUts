using System.Collections.Generic;
namespace NextProjectAfterUTS.Shared.DTOs
{
    public class TrainerDetailDto : TrainerDto 
    {
        public List<CourseDto> Courses { get; set; } = new List<CourseDto>();
    }
}
