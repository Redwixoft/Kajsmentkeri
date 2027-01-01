using Kajsmentkeri.Application.DTOs;

namespace Kajsmentkeri.Application.Interfaces;

public interface IPercentagePredictionService
{
    const int QuestionCount = 10;

    Task<bool> HasUserSubmittedAsync(Guid userId);
    Task SubmitPredictionsAsync(Guid userId, PercentagePredictionDto dto);

    // Recall round: "what do you think you answered a year ago?"
    Task<PercentageRecallStatusDto> GetRecallStatusAsync(Guid userId);
    Task SubmitRecallAsync(Guid userId, IReadOnlyList<int> answers);

    /// <summary>Outcome per question number (1..QuestionCount); null = not yet known.</summary>
    Task<IReadOnlyDictionary<int, bool?>> GetOutcomesAsync();
    Task SetOutcomesAsync(IReadOnlyDictionary<int, bool?> outcomes);

    /// <param name="includePartial">
    /// When true, results of users who already answered the recall round are returned even before
    /// everyone has answered. Admin use only; players must wait for the full reveal.
    /// </param>
    Task<PercentagePredictionConclusionDto> GetConclusionAsync(bool includePartial = false);
}
