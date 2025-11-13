using Microsoft.EntityFrameworkCore;
using MatchGame.Web.Data;
using MatchGame.Web.Models;
using MatchGame.Web.Models.ViewModels;

namespace MatchGame.Web.Services;

public class LeaderboardService : ILeaderboardService
{
    private readonly ApplicationDbContext _context;

    public LeaderboardService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<LeaderboardViewModel> GetLeaderboardAsync(DifficultyLevel? difficulty = null, int topCount = 50)
    {
        var query = _context.LeaderboardEntries
            .Include(l => l.User)
            .AsQueryable();

        if (difficulty.HasValue)
        {
            query = query.Where(l => l.Difficulty == difficulty.Value);
        }

        var entries = await query
            .OrderByDescending(l => l.Score)
            .ThenBy(l => l.BestTime)
            .Take(topCount)
            .Select(l => new LeaderboardEntryViewModel
            {
                DisplayName = l.User.DisplayName ?? l.User.UserName ?? "Anonymous",
                Difficulty = l.Difficulty,
                BestTime = l.BestTime,
                Score = l.Score,
                Moves = l.Moves,
                AchievedDate = l.AchievedDate
            })
            .ToListAsync();

        // Assign ranks
        for (int i = 0; i < entries.Count; i++)
        {
            entries[i].Rank = i + 1;
        }

        return new LeaderboardViewModel
        {
            FilterByDifficulty = difficulty,
            Entries = entries
        };
    }

    public async Task<List<LeaderboardEntryViewModel>> GetUserBestScoresAsync(string userId)
    {
        var entries = await _context.LeaderboardEntries
            .Include(l => l.User)
            .Where(l => l.UserId == userId)
            .OrderBy(l => l.Difficulty)
            .Select(l => new LeaderboardEntryViewModel
            {
                DisplayName = l.User.DisplayName ?? l.User.UserName ?? "Anonymous",
                Difficulty = l.Difficulty,
                BestTime = l.BestTime,
                Score = l.Score,
                Moves = l.Moves,
                AchievedDate = l.AchievedDate
            })
            .ToListAsync();

        return entries;
    }
}
