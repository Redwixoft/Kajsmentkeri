using Kajsmentkeri.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Kajsmentkeri.Web.Pages;

[Authorize]
public class YearlyPredictionsModel : PageModel
{
    private readonly IYearlyPredictionService _service;
    private readonly IPercentagePredictionService _recallService;
    private readonly ICurrentUserService _currentUserService;

    public YearlyPredictionsModel(
        IYearlyPredictionService service,
        IPercentagePredictionService recallService,
        ICurrentUserService currentUserService,
        IConfiguration configuration)
    {
        _service = service;
        _recallService = recallService;
        _currentUserService = currentUserService;

        Year = configuration.GetValue<int>("YearlyPredictions:Year");
        Questions = (configuration.GetSection("YearlyPredictions:Questions").Get<string[]>() ?? [])
            .Where(q => !string.IsNullOrWhiteSpace(q))
            .ToList();
    }

    [BindProperty]
    public List<int?> Answers { get; set; } = new();

    public int Year { get; }

    /// <summary>Empty until this year's questions are added to configuration.</summary>
    public IReadOnlyList<string> Questions { get; }
    public bool AlreadySubmitted { get; private set; }

    public async Task<IActionResult> OnGetAsync()
    {
        if (_currentUserService.UserId is not Guid userId)
            return Challenge();

        if (await MustRecallFirstAsync(userId))
            return RedirectToPage("/PercentagePredictionsRecall");

        AlreadySubmitted = await _service.HasUserSubmittedAsync(userId, Year);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (_currentUserService.UserId is not Guid userId)
            return Challenge();

        if (await MustRecallFirstAsync(userId))
            return RedirectToPage("/PercentagePredictionsRecall");

        if (Questions.Count == 0)
            return RedirectToPage();

        for (var i = 0; i < Questions.Count; i++)
        {
            var value = i < Answers.Count ? Answers[i] : null;
            if (value is null or < 0 or > 100)
                ModelState.AddModelError($"Answers[{i}]", $"Otázka {i + 1}: zadaj číslo od 0 do 100.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                await _service.SubmitAsync(userId, Year, Answers.Take(Questions.Count).Select(a => a!.Value).ToList());
                return RedirectToPage(new { success = true });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        AlreadySubmitted = await _service.HasUserSubmittedAsync(userId, Year);
        return Page();
    }

    // Last year's players recall their old guesses before making new ones.
    private async Task<bool> MustRecallFirstAsync(Guid userId)
    {
        var status = await _recallService.GetRecallStatusAsync(userId);
        return status.HasOriginal && !status.HasRecall;
    }
}
