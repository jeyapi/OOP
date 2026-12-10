using Backend.Api.Models;
using Backend.Api.Services;

namespace Backend.Api.Endpoints;

public static class TeamEndpoints
{
    public static IEndpointRouteBuilder MapTeamEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/teams", async (ITeamService teamService) =>
        {
            var teams = await teamService.GetAllAsync();
            return Results.Ok(teams);
        });

        app.MapGet("/api/teams/{id:int}", async (int id, ITeamService teamService) =>
        {
            var team = await teamService.GetByIdAsync(id);
            return team is null ? Results.NotFound() : Results.Ok(team);
        });

        app.MapPost("/api/teams", async (Team team, ITeamService teamService) =>
        {
            if (team is null)
            {
                return Results.BadRequest();
            }

            var createdTeam = await teamService.AddAsync(team);
            return Results.Created($"/api/teams/{createdTeam.TeamID}", createdTeam);
        });

        app.MapDelete("/api/teams/{id:int}", async (int id, ITeamService teamService) =>
        {
            var wasDeleted = await teamService.DeleteAsync(id);
            return wasDeleted ? Results.NoContent() : Results.NotFound();
        });

        app.MapPut("/api/teams/{id:int}", async (int id, Team team, ITeamService teamService) =>
        {
            var updatedTeam = await teamService.UpdateAsync(id, team);
            return updatedTeam is null ? Results.NotFound() : Results.Ok(updatedTeam);
        });

        app.MapGet("/api/teams/search", async (string query, ITeamService teamService) =>
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Results.BadRequest("The search term is required.");
            }

            var teams = await teamService.SearchAsync(query);
            return Results.Ok(teams);
        });

        return app;
    }
}
