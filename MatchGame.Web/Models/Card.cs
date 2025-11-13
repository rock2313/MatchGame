using System.ComponentModel.DataAnnotations;

namespace MatchGame.Web.Models;

public class Card
{
    public int Id { get; set; }

    public int GameSessionId { get; set; }

    public virtual GameSession GameSession { get; set; } = null!;

    [Required]
    public string Symbol { get; set; } = string.Empty;

    public int Position { get; set; }

    public bool IsMatched { get; set; }

    public bool IsRevealed { get; set; }

    public int PairId { get; set; }
}
