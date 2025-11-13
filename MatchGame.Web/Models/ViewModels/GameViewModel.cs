namespace MatchGame.Web.Models.ViewModels;

public class GameViewModel
{
    public int GameSessionId { get; set; }
    public DifficultyLevel Difficulty { get; set; }
    public List<CardViewModel> Cards { get; set; } = new();
    public double ElapsedTime { get; set; }
    public int MatchesFound { get; set; }
    public int TotalMatches { get; set; }
    public int Moves { get; set; }
    public int GridSize { get; set; }
    public bool IsCompleted { get; set; }
}

public class CardViewModel
{
    public int Id { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public int Position { get; set; }
    public bool IsMatched { get; set; }
    public bool IsRevealed { get; set; }
    public int PairId { get; set; }
}
