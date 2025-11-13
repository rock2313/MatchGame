using MatchGame.Web.Models;
using MatchGame.Web.Models.ViewModels;

namespace MatchGame.Web.Services;

public interface ILeaderboardService
{
    Task<LeaderboardViewModel> GetLeaderboardAsync(DifficultyLevel? difficulty = null, int topCount = 50);
    Task<List<LeaderboardEntryViewModel>> GetUserBestScoresAsync(string userId);
}
