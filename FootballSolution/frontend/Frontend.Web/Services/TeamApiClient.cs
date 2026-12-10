using System.Net;
using System.Net.Http.Json;
using Frontend.Web.Models;

namespace Frontend.Web.Services;

public class TeamApiClient
{
    private readonly HttpClient _httpClient;

    public TeamApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Team>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Team>>("api/teams")
            ?? new List<Team>();
    }

    public async Task<Team?> GetByIdAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/teams/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Team>();
    }

    public async Task<Team> CreateAsync(Team team)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/teams", team);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Team>()
            ?? throw new HttpRequestException("The API returned no created team.");
    }

    public async Task<bool> UpdateAsync(int id, Team team)
    {
        using var response = await _httpClient.PutAsJsonAsync($"api/teams/{id}", team);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var response = await _httpClient.DeleteAsync($"api/teams/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<List<Team>> SearchAsync(string query)
    {
        var encodedQuery = Uri.EscapeDataString(query);

        return await _httpClient.GetFromJsonAsync<List<Team>>(
            $"api/teams/search?query={encodedQuery}")
            ?? new List<Team>();
    }
}