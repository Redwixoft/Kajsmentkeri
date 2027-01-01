using Kajsmentkeri.Domain;
using Microsoft.EntityFrameworkCore;

namespace Kajsmentkeri.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Championship> Championships => Set<Championship>();
    public DbSet<ChampionshipScoringRules> ChampionshipScoringRules => Set<ChampionshipScoringRules>();
    public DbSet<Match> Matches => Set<Match>();
    public DbSet<Prediction> Predictions => Set<Prediction>();
    public DbSet<PredictionAuditLog> PredictionAuditLogs => Set<PredictionAuditLog>();
    public DbSet<ChampionshipWinnerPrediction> ChampionshipWinnerPredictions => Set<ChampionshipWinnerPrediction>();
    public DbSet<PercentagePrediction> PercentagePredictions => Set<PercentagePrediction>();
    public DbSet<PercentagePredictionRecall> PercentagePredictionRecalls => Set<PercentagePredictionRecall>();
    public DbSet<PercentagePredictionOutcome> PercentagePredictionOutcomes => Set<PercentagePredictionOutcome>();
    public DbSet<YearlyPrediction> YearlyPredictions => Set<YearlyPrediction>();
    public DbSet<ChampionshipParticipation> ChampionshipParticipations => Set<ChampionshipParticipation>();
    public DbSet<SafeLock> SafeLocks => Set<SafeLock>();
    public DbSet<SecretSantaRuleAssignment> SecretSantaRuleAssignments => Set<SecretSantaRuleAssignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // FK between Championship → ScoringRules (1:1)
        modelBuilder.Entity<Championship>()
            .HasOne(c => c.ScoringRules)
            .WithOne(sr => sr.Championship)
            .HasForeignKey<ChampionshipScoringRules>(sr => sr.ChampionshipId)
            .OnDelete(DeleteBehavior.Restrict);

        // Championship → Match (1:N)
        modelBuilder.Entity<Match>()
            .HasOne(m => m.Championship)
            .WithMany(c => c.Matches)
            .HasForeignKey(m => m.ChampionshipId)
            .OnDelete(DeleteBehavior.Restrict);

        // Prediction → Match (many predictions per match)
        modelBuilder.Entity<Prediction>()
            .HasOne(p => p.Match)
            .WithMany(m => m.Predictions)
            .HasForeignKey(p => p.MatchId)
            .OnDelete(DeleteBehavior.Restrict);

        // Postgres does not auto-create FK indexes — these serve the
        // championship-filtered match queries and prediction-to-match joins
        modelBuilder.Entity<Match>()
            .HasIndex(m => new { m.ChampionshipId, m.StartTimeUtc });

        modelBuilder.Entity<Prediction>()
            .HasIndex(p => p.MatchId);

        // No AppUser nav – but we still reference UserId
        // So enforce one prediction per user per match
        modelBuilder.Entity<Prediction>()
            .HasIndex(p => new { p.UserId, p.MatchId })
            .IsUnique();

        // ChampionshipWinnerPrediction
        modelBuilder.Entity<ChampionshipWinnerPrediction>()
            .HasOne(p => p.Championship)
            .WithMany()
            .HasForeignKey(p => p.ChampionshipId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ChampionshipWinnerPrediction>()
            .HasIndex(p => new { p.UserId, p.ChampionshipId })
            .IsUnique();

        // PercentagePrediction
        modelBuilder.Entity<PercentagePrediction>()
            .HasIndex(p => p.UserId)
            .IsUnique();

        modelBuilder.Entity<PercentagePredictionRecall>()
            .HasIndex(p => p.UserId)
            .IsUnique();

        modelBuilder.Entity<PercentagePredictionOutcome>(e =>
        {
            e.HasKey(o => o.QuestionNumber);
            e.Property(o => o.QuestionNumber).ValueGeneratedNever();
        });

        modelBuilder.Entity<YearlyPrediction>()
            .HasIndex(p => new { p.UserId, p.Year })
            .IsUnique();

        // ChampionshipParticipation
        modelBuilder.Entity<ChampionshipParticipation>()
            .HasOne(p => p.Championship)
            .WithMany()
            .HasForeignKey(p => p.ChampionshipId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ChampionshipParticipation>()
            .HasIndex(p => new { p.UserId, p.ChampionshipId })
            .IsUnique();

        // PredictionAuditLog — queried by MatchId in audit log lookups
        modelBuilder.Entity<PredictionAuditLog>()
            .HasIndex(p => p.MatchId);

        // SafeLock
        modelBuilder.Entity<SafeLock>()
            .HasOne(sl => sl.Match)
            .WithMany()
            .HasForeignKey(sl => sl.MatchId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SafeLock>()
            .HasIndex(sl => new { sl.OwnerUserId, sl.MatchId })
            .IsUnique();

        // SecretSantaRuleAssignment — each rule can belong to only one user
        modelBuilder.Entity<SecretSantaRuleAssignment>(e =>
        {
            e.Property(a => a.UserNickname).HasMaxLength(256).IsRequired();
            e.Property(a => a.RuleText).HasMaxLength(500).IsRequired();
            e.HasIndex(a => a.RuleText).IsUnique();
            e.HasIndex(a => a.UserId);
        });
    }
}
