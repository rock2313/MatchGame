using MatchGame.Web.Models;
using MatchGame.Web.Models.ViewModels;

namespace MatchGame.Web.Services;

public interface IGameService
{
    Task<GameViewModel> CreateNewGameAsync(string userId, DifficultyLevel difficulty);
    Task<GameViewModel?> GetGameAsync(int gameSessionId);
    Task<bool> RevealCardAsync(int gameSessionId, int cardId);
    Task<GameViewModel> UpdateGameStateAsync(int gameSessionId, int matchesFound, double elapsedTime, int moves);
    Task<bool> CompleteGameAsync(int gameSessionId);
    Task<GameStatistics> GetUserStatisticsAsync(string userId);
    int GetGridSizeForDifficulty(DifficultyLevel difficulty);
}
