using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using NextProjectAfterUTS.Shared.DTOs;
using NextProjectAfterUTS.Shared.Services;
using System;

namespace NextProjectAfterUTS.Shared.Services
{
    public class CourseService(HttpClient httpClient) : ICourseService
    {
        private const string ApiBaseUrl = "api/EnglishCourses";
        private readonly HttpClient httpClient = httpClient;
        public async Task<List<CourseDto>> GetCourses(string searchTerm = "")
        {
            var url = string.IsNullOrEmpty(searchTerm)
                             ? ApiBaseUrl
                             : $"{ApiBaseUrl}?search={Uri.EscapeDataString(searchTerm)}";

            var courses = await httpClient.GetFromJsonAsync<List<CourseDto>>(url);
            return courses ?? new List<CourseDto>();
        }

        public async Task<CourseDto> GetCourseDetails(int id)
        {
            var response = await httpClient.GetAsync($"{ApiBaseUrl}/{id}");
            response.EnsureSuccessStatusCode();

            var course = await response.Content.ReadFromJsonAsync<CourseDto>();
            return course ?? throw new InvalidOperationException($"Course with ID {id} not found.");
        }
        public async Task<CourseDto> CreateCourse(CourseCreateUpdateDto courseDto)
        {
            var response = await httpClient.PostAsJsonAsync(ApiBaseUrl, courseDto);
            response.EnsureSuccessStatusCode();

            var createdCourse = await response.Content.ReadFromJsonAsync<CourseDto>();
            return createdCourse ?? throw new InvalidOperationException("Failed to get created course data.");
        }

        public async Task UpdateCourse(int id, CourseCreateUpdateDto courseDto)
        {
            var response = await httpClient.PutAsJsonAsync($"{ApiBaseUrl}/{id}", courseDto);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteCourse(int id)
        {
            var response = await httpClient.DeleteAsync($"{ApiBaseUrl}/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
