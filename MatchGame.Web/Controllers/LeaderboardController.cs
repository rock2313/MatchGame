using Microsoft.AspNetCore.Mvc;
using MatchGame.Web.Models;
using MatchGame.Web.Services;

namespace MatchGame.Web.Controllers;

public class LeaderboardController : Controller
{
    private readonly ILeaderboardService _leaderboardService;

    public LeaderboardController(ILeaderboardService leaderboardService)
    {
        _leaderboardService = leaderboardService;
    }

    public async Task<IActionResult> Index(DifficultyLevel? difficulty = null)
    {
        var leaderboard = await _leaderboardService.GetLeaderboardAsync(difficulty);
        return View(leaderboard);
    }
}
