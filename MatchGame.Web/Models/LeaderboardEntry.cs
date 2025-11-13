using System.ComponentModel.DataAnnotations;

namespace MatchGame.Web.Models;

public class LeaderboardEntry
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public virtual ApplicationUser User { get; set; } = null!;

    public DifficultyLevel Difficulty { get; set; }

    public double BestTime { get; set; }

    public int Score { get; set; }

    public int Moves { get; set; }

    public DateTime AchievedDate { get; set; }
}
