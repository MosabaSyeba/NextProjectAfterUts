using System.Collections.Generic;
using System.Threading.Tasks;
using NextProjectAfterUTS.Shared.DTOs; 
namespace NextProjectAfterUTS.Shared.Services
{
    public interface ITrainerService
    {
        Task<List<TrainerDto>> GetTrainers(string searchTerm = "");
        Task DeleteTrainer(int id);
        Task<TrainerDetailDto> GetTrainerDetails(int id);
        Task<TrainerDto> CreateTrainer(TrainerCreateUpdateDto trainerDto);
        Task UpdateTrainer(int id, TrainerCreateUpdateDto trainerDto);
    }
}
