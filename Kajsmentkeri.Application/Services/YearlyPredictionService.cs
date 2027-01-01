using Kajsmentkeri.Application.Interfaces;
using Kajsmentkeri.Domain;
using Kajsmentkeri.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kajsmentkeri.Application.Services;

public class YearlyPredictionService : IYearlyPredictionService
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

    public YearlyPredictionService(IDbContextFactory<AppDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<bool> HasUserSubmittedAsync(Guid userId, int year)
    {
        using var context = _dbContextFactory.CreateDbContext();
        return await context.YearlyPredictions.AnyAsync(p => p.UserId == userId && p.Year == year);
    }

    public async Task SubmitAsync(Guid userId, int year, IReadOnlyList<int> answers)
    {
        if (answers.Count == 0 || answers.Any(a => a < 0 || a > 100))
            throw new InvalidOperationException("Každá odpoveď musí byť číslo od 0 do 100.");

        using var context = _dbContextFactory.CreateDbContext();

        if (await context.YearlyPredictions.AnyAsync(p => p.UserId == userId && p.Year == year))
            throw new InvalidOperationException("Tipy na tento rok si už odoslal.");

        context.YearlyPredictions.Add(new YearlyPrediction
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Year = year,
            CreatedAt = DateTime.UtcNow,
            Answers = answers.ToArray()
        });
        await context.SaveChangesAsync();
    }
}
