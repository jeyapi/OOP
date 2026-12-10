using System.ComponentModel.DataAnnotations;

namespace Frontend.Web.Models;

public class Team
{
    public int TeamID { get; set; }

    [Display(Name = "Team name")]
    [Required(ErrorMessage = "{0} Must Be Filled In.")]
    [MaxLength(100)]
    public string TeamName { get; set; } = string.Empty;

    [Required(ErrorMessage = "{0} Must Be Filled In.")]
    [MaxLength(100)]
    public string Country { get; set; } = string.Empty;

    [Required(ErrorMessage = "{0} Must Be Filled In.")]
    [MaxLength(100)]
    public string League { get; set; } = string.Empty;

    [Display(Name = "Founded year")]
    [Range(1850, 2026, ErrorMessage = "Founded year must be between 1850 and 2026.")]
    public int FoundedYear { get; set; } = 2000;

    [Required(ErrorMessage = "{0} Must Be Filled In.")]
    [MaxLength(100)]
    public string Coach { get; set; } = string.Empty;

    [Required(ErrorMessage = "{0} Must Be Filled In.")]
    [MaxLength(100)]
    public string Stadium { get; set; } = string.Empty;

    [Display(Name = "Stadium capacity")]
    [Range(0, 200000, ErrorMessage = "Capacity cannot be negative.")]
    public int StadiumCapacity { get; set; }

    [Display(Name = "Matches played")]
    [Range(0, int.MaxValue)]
    public int MatchesPlayed { get; set; }

    [Range(0, int.MaxValue)]
    public int Wins { get; set; }

    [Range(0, int.MaxValue)]
    public int Draws { get; set; }

    [Range(0, int.MaxValue)]
    public int Losses { get; set; }

    [Display(Name = "Goals for")]
    [Range(0, int.MaxValue)]
    public int GoalsFor { get; set; }

    [Display(Name = "Goals against")]
    [Range(0, int.MaxValue)]
    public int GoalsAgainst { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Points cannot be negative.")]
    public int Points { get; set; }

    [Range(0, int.MaxValue)]
    public int Trophies { get; set; }
}