namespace Kajsmentkeri.Application.Interfaces;

public interface IYearlyPredictionService
{
    Task<bool> HasUserSubmittedAsync(Guid userId, int year);
    Task SubmitAsync(Guid userId, int year, IReadOnlyList<int> answers);
}
