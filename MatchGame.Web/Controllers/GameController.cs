using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MatchGame.Web.Models;
using MatchGame.Web.Services;

namespace MatchGame.Web.Controllers;

[Authorize]
public class GameController : Controller
{
    private readonly IGameService _gameService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<GameController> _logger;

    public GameController(
        IGameService gameService,
        UserManager<ApplicationUser> userManager,
        ILogger<GameController> logger)
    {
        _gameService = gameService;
        _userManager = userManager;
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> StartGame(DifficultyLevel difficulty)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        try
        {
            var game = await _gameService.CreateNewGameAsync(user.Id, difficulty);
            return RedirectToAction(nameof(Play), new { id = game.GameSessionId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting game");
            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> Play(int id)
    {
        var game = await _gameService.GetGameAsync(id);
        if (game == null)
            return NotFound();

        return View(game);
    }

    [HttpPost]
    public async Task<IActionResult> RevealCard(int gameSessionId, int cardId)
    {
        var result = await _gameService.RevealCardAsync(gameSessionId, cardId);
        return Json(new { success = result });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateGameState(int gameSessionId, int matchesFound, double elapsedTime, int moves)
    {
        try
        {
            var game = await _gameService.UpdateGameStateAsync(gameSessionId, matchesFound, elapsedTime, moves);
            return Json(new { success = true, game });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating game state");
            return Json(new { success = false, error = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CompleteGame(int gameSessionId)
    {
        try
        {
            var result = await _gameService.CompleteGameAsync(gameSessionId);
            return Json(new { success = result });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error completing game");
            return Json(new { success = false, error = ex.Message });
        }
    }

    public async Task<IActionResult> Statistics()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        var stats = await _gameService.GetUserStatisticsAsync(user.Id);
        return View(stats);
    }
}
