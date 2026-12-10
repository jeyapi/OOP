using Backend.Api.Models;

namespace Backend.Api.Services;

public interface ITeamService
{
    Task<IEnumerable<Team>> GetAllAsync();
    Task<Team?> GetByIdAsync(int id);
    Task<Team> AddAsync(Team team);
    Task<bool> DeleteAsync(int id);
    Task<Team?> UpdateAsync(int id, Team team);
    Task<IEnumerable<Team>> SearchAsync(string term);
    Task SeedAsync();
}
