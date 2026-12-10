using MongoDB.Bson.Serialization.Attributes;

namespace Backend.Api.Models;

public abstract class SportsClub
{
    [BsonId]
    public int TeamID { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string League { get; set; } = string.Empty;
    public int FoundedYear { get; set; }
    public string Coach { get; set; } = string.Empty;
    public string Stadium { get; set; } = string.Empty;
    public int StadiumCapacity { get; set; }
}
