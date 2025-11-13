using Microsoft.AspNetCore.Identity;

namespace MatchGame.Web.Models;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
    public DateTime RegisteredDate { get; set; } = DateTime.UtcNow;
    public int GamesPlayed { get; set; }
    public int GamesWon { get; set; }
    public double BestTime { get; set; }

    public virtual ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();
}
