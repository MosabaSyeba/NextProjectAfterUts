using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using NextProjectAfterUTS.Shared.DTOs;
using NextProjectAfterUTS.Shared.Services;
using System;

namespace NextProjectAfterUTS.Shared.Services;

public class TrainerService(HttpClient httpClient) : ITrainerService
{
    private const string ApiBaseUrl = "api/Trainers";
    public async Task<List<TrainerDto>> GetTrainers(string searchTerm = "")
    {
        var url = string.IsNullOrEmpty(searchTerm)
                      ? ApiBaseUrl
                      : $"{ApiBaseUrl}?search={Uri.EscapeDataString(searchTerm)}";
        var trainers = await httpClient.GetFromJsonAsync<List<TrainerDto>>(url);

        return trainers ?? new List<TrainerDto>();
    }

    public async Task<TrainerDetailDto> GetTrainerDetails(int id)
    {
        var response = await httpClient.GetAsync($"{ApiBaseUrl}/{id}");
        response.EnsureSuccessStatusCode();

        var trainer = await response.Content.ReadFromJsonAsync<TrainerDetailDto>();
        return trainer ?? throw new InvalidOperationException($"Trainer Detail with ID {id} not found or data is null.");
    }

    public async Task<TrainerDto> CreateTrainer(TrainerCreateUpdateDto trainerDto)
    {
        var response = await httpClient.PostAsJsonAsync(ApiBaseUrl, trainerDto);
        response.EnsureSuccessStatusCode();

        var createdTrainer = await response.Content.ReadFromJsonAsync<TrainerDto>();
        return createdTrainer ?? throw new InvalidOperationException("Failed to get created trainer data.");
    }

    public async Task UpdateTrainer(int id, TrainerCreateUpdateDto trainerDto)
    {
        var response = await httpClient.PutAsJsonAsync($"{ApiBaseUrl}/{id}", trainerDto);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteTrainer(int id)
    {
        var response = await httpClient.DeleteAsync($"{ApiBaseUrl}/{id}");
        response.EnsureSuccessStatusCode();
    }
}
