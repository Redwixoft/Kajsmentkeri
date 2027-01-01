using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Kajsmentkeri.Web.Pages;

/// <summary>
/// Entry point kept for the original URL. Last year's round is closed, so this only forwards to
/// this year's predictions, which send last year's players through the recall page first.
/// </summary>
[Authorize]
public class PercentagePredictionsModel : PageModel
{
    public IActionResult OnGet() => RedirectToPage("/YearlyPredictions");

    public IActionResult OnPost() => RedirectToPage("/YearlyPredictions");
}
