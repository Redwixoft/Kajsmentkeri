namespace Kajsmentkeri.Domain;

/// <summary>
/// A user's 0–100 % guesses for one year's questions. One row per user per year.
/// <see cref="Answers"/> follows the order of the questions in configuration (YearlyPredictions:Questions).
/// </summary>
public class YearlyPrediction
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int Year { get; set; }
    public DateTime CreatedAt { get; set; }
    public int[] Answers { get; set; } = [];
}
