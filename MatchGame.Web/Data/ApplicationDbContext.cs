using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MatchGame.Web.Models;

namespace MatchGame.Web.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<GameSession> GameSessions { get; set; }
    public DbSet<Card> Cards { get; set; }
    public DbSet<LeaderboardEntry> LeaderboardEntries { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure relationships
        builder.Entity<GameSession>()
            .HasOne(g => g.User)
            .WithMany(u => u.GameSessions)
            .HasForeignKey(g => g.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Card>()
            .HasOne(c => c.GameSession)
            .WithMany(g => g.Cards)
            .HasForeignKey(c => c.GameSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<LeaderboardEntry>()
            .HasOne(l => l.User)
            .WithMany()
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes for better query performance
        builder.Entity<GameSession>()
            .HasIndex(g => g.UserId);

        builder.Entity<GameSession>()
            .HasIndex(g => g.Difficulty);

        builder.Entity<LeaderboardEntry>()
            .HasIndex(l => new { l.Difficulty, l.BestTime });

        builder.Entity<LeaderboardEntry>()
            .HasIndex(l => new { l.Difficulty, l.Score });
    }
}
