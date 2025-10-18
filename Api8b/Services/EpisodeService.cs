// Services/EpisodeService.cs

using Api8b.Interfaces;
using Api8b.Models;
using System.Text.Json;

namespace Api8b.Services
{
    public class EpisodeService : IEpisodeService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://rickandmortyapi.com/api/";

        private readonly string _baseUrl;
        public EpisodeService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _baseUrl = configuration["ApiSettings:RickAndMortyBaseUrl"] ?? "";
        }

        public async Task<List<Episode>> GetEpisodesAsync()
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}episode");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

                var apiResponse = JsonSerializer.Deserialize<ApiResponse<Episode>>(
                    content,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                return apiResponse?.Results ?? new List<Episode>();
            }

            throw new HttpRequestException($"Error al consumir la API de Rick and Morty: {response.StatusCode}");
        }
    }
}