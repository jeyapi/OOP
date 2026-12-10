using Frontend.Web.Models;
using Frontend.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages;

public class DetailsModel : PageModel
{
    private readonly TeamApiClient _teams;

    public DetailsModel(TeamApiClient teams)
    {
        _teams = teams;
    }

    [BindProperty]
    public Team Input { get; set; } = new();

    public bool IsNew { get; private set; }
    public bool CanDisplay { get; private set; }
    public string? ErrorMessage { get; private set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            Input = new Team();
            IsNew = true;
            CanDisplay = true;
            return Page();
        }

        try
        {
            var team = await _teams.GetByIdAsync(id.Value);

            if (team is null)
            {
                return NotFound();
            }

            Input = team;
            IsNew = false;
            CanDisplay = true;
            return Page();
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ErrorMessage = "Team details could not be loaded. Please try again later.";
            return Page();
        }
    }

    public async Task<IActionResult> OnPostNewAsync()
    {
        IsNew = true;
        CanDisplay = true;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            Input.TeamID = 0;
            await _teams.CreateAsync(Input);
            return RedirectToPage("./Index");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ModelState.AddModelError(string.Empty,
                "The request could not be completed. Check the team list before trying again.");
            return Page();
        }
    }

    public async Task<IActionResult> OnPostEditAsync(int id)
    {
        IsNew = false;
        CanDisplay = true;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            Input.TeamID = id;
            var updated = await _teams.UpdateAsync(id, Input);

            if (!updated)
            {
                return NotFound();
            }

            return RedirectToPage("./Index");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ModelState.AddModelError(string.Empty,
                "The update could not be confirmed. Check the team list before trying again.");
            return Page();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        IsNew = false;
        CanDisplay = true;

        try
        {
            var deleted = await _teams.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return RedirectToPage("./Index");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            ErrorMessage = "Deletion could not be confirmed. Return to the list to check the current state.";
            return Page();
        }
    }
}