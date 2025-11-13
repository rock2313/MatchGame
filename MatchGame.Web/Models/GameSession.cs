using System.ComponentModel.DataAnnotations;

namespace MatchGame.Web.Models;

public class GameSession
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public virtual ApplicationUser User { get; set; } = null!;

    public DifficultyLevel Difficulty { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public double ElapsedTime { get; set; }

    public int MatchesFound { get; set; }

    public int TotalMatches { get; set; }

    public int Moves { get; set; }

    public bool IsCompleted { get; set; }

    public int Score { get; set; }

    public virtual ICollection<Card> Cards { get; set; } = new List<Card>();
}
