namespace MatchGame.Web.Models;

public class GameStatistics
{
    public int TotalGames { get; set; }
    public int CompletedGames { get; set; }
    public double AverageTime { get; set; }
    public double BestTime { get; set; }
    public int TotalMoves { get; set; }
    public double AverageMoves { get; set; }
    public Dictionary<DifficultyLevel, int> GamesByDifficulty { get; set; } = new();
    public double WinRate => TotalGames > 0 ? (double)CompletedGames / TotalGames * 100 : 0;
}
