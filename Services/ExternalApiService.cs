using System.Text.Json;
using MiPrimerAPI.Models;

namespace MiPrimerAPI.Services;

public class ExternalApiService
{
    private readonly HttpClient _httpClient;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ExternalApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Consume la API externa y deserializa el JSON a una lista tipada de User (Bonus del taller)
    public async Task<List<User>> GetUsersAsync(int page = 1)
    {
        var response = await _httpClient.GetAsync($"https://reqres.in/api/users?page={page}");
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var users = JsonSerializer.Deserialize<UserResponse>(content, _jsonOptions);

        return users?.Data ?? new List<User>();
    }

    // Devuelve la respuesta JSON cruda de la API externa
    public async Task<string> GetUsersRawAsync(int page = 1)
    {
        var response = await _httpClient.GetAsync($"https://reqres.in/api/users?page={page}");

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Error al consumir la API externa de usuarios (HTTP {(int)response.StatusCode}).");

        return await response.Content.ReadAsStringAsync();
    }
}
