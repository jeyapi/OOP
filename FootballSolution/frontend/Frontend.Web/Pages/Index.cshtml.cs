using Frontend.Web.Models;
using Frontend.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages;

public class IndexModel : PageModel
{
    private readonly TeamApiClient _teams;

    public IndexModel(TeamApiClient teams)
    {
        _teams = teams;
    }

    [BindProperty(SupportsGet = true)]
    public string? Query { get; set; }

    public List<Team> Items { get; private set; } = new();
    public string? ErrorMessage { get; private set; }

    public async Task OnGetAsync()
    {
        try
        {
            Query = Query?.Trim();
            Items = string.IsNullOrWhiteSpace(Query)
                ? await _teams.GetAllAsync()
                : await _teams.SearchAsync(Query);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ErrorMessage = "Teams could not be loaded. Please try again later.";
        }
    }
}