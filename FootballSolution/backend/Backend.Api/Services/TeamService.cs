using Backend.Api.Models;
using MongoDB.Driver;

namespace Backend.Api.Services;

public class TeamService : ITeamService
{
    private readonly IMongoCollection<Team> _teams;

    public TeamService(IMongoClient client, IConfiguration configuration)
    {
        var dbName = configuration["MongoDb:DatabaseName"] ?? "FootballDb";
        var database = client.GetDatabase(dbName);
        _teams = database.GetCollection<Team>("Teams");
    }

    public async Task<IEnumerable<Team>> GetAllAsync()
    {
        return await _teams.Find(_ => true)
            .SortByDescending(t => t.Points)
            .ToListAsync();
    }

    public async Task<Team?> GetByIdAsync(int id)
    {
        return await _teams.Find(t => t.TeamID == id).FirstOrDefaultAsync();
    }

    public async Task<Team> AddAsync(Team team)
    {
        var existingTeams = await _teams.Find(_ => true).ToListAsync();
        team.TeamID = existingTeams.Count == 0 ? 1 : existingTeams.Max(t => t.TeamID) + 1;

        await _teams.InsertOneAsync(team);
        return team;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var result = await _teams.DeleteOneAsync(t => t.TeamID == id);
        return result.DeletedCount > 0;
    }

    public async Task<Team?> UpdateAsync(int id, Team team)
    {
        team.TeamID = id;
        var result = await _teams.ReplaceOneAsync(t => t.TeamID == id, team);

        return result.MatchedCount == 0 ? null : team;
    }

    public async Task<IEnumerable<Team>> SearchAsync(string term)
    {
        var lowerTerm = term.ToLower();
        return await _teams
            .Find(t => t.TeamName.ToLower().Contains(lowerTerm)
                    || t.Country.ToLower().Contains(lowerTerm)
                    || t.League.ToLower().Contains(lowerTerm))
            .SortByDescending(t => t.Points)
            .ToListAsync();
    }

    public async Task SeedAsync()
    {
        var indexKeys = Builders<Team>.IndexKeys.Ascending(t => t.TeamName);
        await _teams.Indexes.CreateOneAsync(new CreateIndexModel<Team>(indexKeys));

        if (await _teams.CountDocumentsAsync(_ => true) > 0)
        {
            return;
        }

        var initialTeams = new List<Team>
        {
            new()
            {
                TeamID = 1, TeamName = "FC Barcelona", Country = "Spain", League = "La Liga",
                FoundedYear = 1899, Coach = "Hansi Flick", Stadium = "Spotify Camp Nou", StadiumCapacity = 99354,
                MatchesPlayed = 15, Wins = 12, Draws = 1, Losses = 2, GoalsFor = 42, GoalsAgainst = 16, Points = 37, Trophies = 27
            },
            new()
            {
                TeamID = 2, TeamName = "Bayern Munich", Country = "Germany", League = "Bundesliga",
                FoundedYear = 1900, Coach = "Vincent Kompany", Stadium = "Allianz Arena", StadiumCapacity = 75024,
                MatchesPlayed = 14, Wins = 11, Draws = 3, Losses = 0, GoalsFor = 41, GoalsAgainst = 11, Points = 36, Trophies = 33
            },
            new()
            {
                TeamID = 3, TeamName = "Liverpool", Country = "England", League = "Premier League",
                FoundedYear = 1892, Coach = "Arne Slot", Stadium = "Anfield", StadiumCapacity = 61276,
                MatchesPlayed = 15, Wins = 11, Draws = 2, Losses = 2, GoalsFor = 33, GoalsAgainst = 13, Points = 35, Trophies = 19
            },
            new()
            {
                TeamID = 4, TeamName = "Real Madrid", Country = "Spain", League = "La Liga",
                FoundedYear = 1902, Coach = "Xabi Alonso", Stadium = "Santiago Bernabeu", StadiumCapacity = 81044,
                MatchesPlayed = 15, Wins = 11, Draws = 2, Losses = 2, GoalsFor = 34, GoalsAgainst = 14, Points = 35, Trophies = 36
            },
            new()
            {
                TeamID = 5, TeamName = "Paris Saint-Germain", Country = "France", League = "Ligue 1",
                FoundedYear = 1970, Coach = "Luis Enrique", Stadium = "Parc des Princes", StadiumCapacity = 47929,
                MatchesPlayed = 14, Wins = 10, Draws = 3, Losses = 1, GoalsFor = 38, GoalsAgainst = 12, Points = 33, Trophies = 12
            },
            new()
            {
                TeamID = 6, TeamName = "Inter Milan", Country = "Italy", League = "Serie A",
                FoundedYear = 1908, Coach = "Simone Inzaghi", Stadium = "San Siro", StadiumCapacity = 75817,
                MatchesPlayed = 15, Wins = 10, Draws = 3, Losses = 2, GoalsFor = 34, GoalsAgainst = 15, Points = 33, Trophies = 20
            },
            new()
            {
                TeamID = 7, TeamName = "Arsenal", Country = "England", League = "Premier League",
                FoundedYear = 1886, Coach = "Mikel Arteta", Stadium = "Emirates Stadium", StadiumCapacity = 60704,
                MatchesPlayed = 15, Wins = 9, Draws = 4, Losses = 2, GoalsFor = 29, GoalsAgainst = 14, Points = 31, Trophies = 13
            },
            new()
            {
                TeamID = 8, TeamName = "Manchester City", Country = "England", League = "Premier League",
                FoundedYear = 1880, Coach = "Pep Guardiola", Stadium = "Etihad Stadium", StadiumCapacity = 53400,
                MatchesPlayed = 15, Wins = 9, Draws = 3, Losses = 3, GoalsFor = 31, GoalsAgainst = 19, Points = 30, Trophies = 10
            },
            new()
            {
                TeamID = 9, TeamName = "Atletico Madrid", Country = "Spain", League = "La Liga",
                FoundedYear = 1903, Coach = "Diego Simeone", Stadium = "Riyadh Air Metropolitano", StadiumCapacity = 70460,
                MatchesPlayed = 15, Wins = 9, Draws = 3, Losses = 3, GoalsFor = 26, GoalsAgainst = 11, Points = 30, Trophies = 11
            },
            new()
            {
                TeamID = 10, TeamName = "AC Milan", Country = "Italy", League = "Serie A",
                FoundedYear = 1899, Coach = "Sergio Conceicao", Stadium = "San Siro", StadiumCapacity = 75817,
                MatchesPlayed = 15, Wins = 8, Draws = 4, Losses = 3, GoalsFor = 25, GoalsAgainst = 16, Points = 28, Trophies = 19
            },
            new()
            {
                TeamID = 11, TeamName = "Chelsea", Country = "England", League = "Premier League",
                FoundedYear = 1905, Coach = "Enzo Maresca", Stadium = "Stamford Bridge", StadiumCapacity = 40341,
                MatchesPlayed = 15, Wins = 8, Draws = 3, Losses = 4, GoalsFor = 28, GoalsAgainst = 17, Points = 27, Trophies = 6
            },
            new()
            {
                TeamID = 12, TeamName = "Tottenham Hotspur", Country = "England", League = "Premier League",
                FoundedYear = 1882, Coach = "Thomas Frank", Stadium = "Tottenham Hotspur Stadium", StadiumCapacity = 62850,
                MatchesPlayed = 15, Wins = 8, Draws = 2, Losses = 5, GoalsFor = 27, GoalsAgainst = 20, Points = 26, Trophies = 8
            },
            new()
            {
                TeamID = 13, TeamName = "Borussia Dortmund", Country = "Germany", League = "Bundesliga",
                FoundedYear = 1909, Coach = "Niko Kovac", Stadium = "Signal Iduna Park", StadiumCapacity = 81365,
                MatchesPlayed = 14, Wins = 8, Draws = 4, Losses = 2, GoalsFor = 29, GoalsAgainst = 16, Points = 28, Trophies = 8
            },
            new()
            {
                TeamID = 14, TeamName = "Bayer Leverkusen", Country = "Germany", League = "Bundesliga",
                FoundedYear = 1904, Coach = "Kasper Hjulmand", Stadium = "BayArena", StadiumCapacity = 30210,
                MatchesPlayed = 14, Wins = 7, Draws = 4, Losses = 3, GoalsFor = 25, GoalsAgainst = 18, Points = 25, Trophies = 4
            },
            new()
            {
                TeamID = 15, TeamName = "Juventus", Country = "Italy", League = "Serie A",
                FoundedYear = 1897, Coach = "Igor Tudor", Stadium = "Allianz Stadium", StadiumCapacity = 41507,
                MatchesPlayed = 15, Wins = 7, Draws = 5, Losses = 3, GoalsFor = 24, GoalsAgainst = 15, Points = 26, Trophies = 36
            },
            new()
            {
                TeamID = 16, TeamName = "Napoli", Country = "Italy", League = "Serie A",
                FoundedYear = 1926, Coach = "Antonio Conte", Stadium = "Stadio Diego Armando Maradona", StadiumCapacity = 54726,
                MatchesPlayed = 15, Wins = 7, Draws = 4, Losses = 4, GoalsFor = 22, GoalsAgainst = 17, Points = 25, Trophies = 4
            },
            new()
            {
                TeamID = 17, TeamName = "Marseille", Country = "France", League = "Ligue 1",
                FoundedYear = 1899, Coach = "Roberto De Zerbi", Stadium = "Stade Velodrome", StadiumCapacity = 67394,
                MatchesPlayed = 14, Wins = 7, Draws = 3, Losses = 4, GoalsFor = 24, GoalsAgainst = 18, Points = 24, Trophies = 9
            },
            new()
            {
                TeamID = 18, TeamName = "Monaco", Country = "France", League = "Ligue 1",
                FoundedYear = 1924, Coach = "Adi Hutter", Stadium = "Stade Louis II", StadiumCapacity = 18523,
                MatchesPlayed = 14, Wins = 7, Draws = 2, Losses = 5, GoalsFor = 23, GoalsAgainst = 20, Points = 23, Trophies = 8
            },
            new()
            {
                TeamID = 19, TeamName = "Ajax", Country = "Netherlands", League = "Eredivisie",
                FoundedYear = 1900, Coach = "John Heitinga", Stadium = "Johan Cruyff Arena", StadiumCapacity = 55865,
                MatchesPlayed = 15, Wins = 9, Draws = 3, Losses = 3, GoalsFor = 30, GoalsAgainst = 15, Points = 30, Trophies = 36
            },
            new()
            {
                TeamID = 20, TeamName = "Porto", Country = "Portugal", League = "Primeira Liga",
                FoundedYear = 1893, Coach = "Francesco Farioli", Stadium = "Estadio do Dragao", StadiumCapacity = 50033,
                MatchesPlayed = 14, Wins = 9, Draws = 3, Losses = 2, GoalsFor = 26, GoalsAgainst = 11, Points = 30, Trophies = 30
            }
        };

        await _teams.InsertManyAsync(initialTeams);
    }
}