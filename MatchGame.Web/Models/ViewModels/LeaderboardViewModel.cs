namespace MatchGame.Web.Models.ViewModels;

public class LeaderboardViewModel
{
    public DifficultyLevel? FilterByDifficulty { get; set; }
    public List<LeaderboardEntryViewModel> Entries { get; set; } = new();
}

public class LeaderboardEntryViewModel
{
    public string DisplayName { get; set; } = string.Empty;
    public DifficultyLevel Difficulty { get; set; }
    public double BestTime { get; set; }
    public int Score { get; set; }
    public int Moves { get; set; }
    public DateTime AchievedDate { get; set; }
    public int Rank { get; set; }
}
