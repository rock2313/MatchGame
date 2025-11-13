using Microsoft.EntityFrameworkCore;
using MatchGame.Web.Data;
using MatchGame.Web.Models;
using MatchGame.Web.Models.ViewModels;

namespace MatchGame.Web.Services;

public class GameService : IGameService
{
    private readonly ApplicationDbContext _context;
    private static readonly List<string> EmojiSymbols = new()
    {
        "🖊️", "📦", "⚖️", "💖", "💻", "🚙", "📔", "🚴‍",
        "🎮", "🎨", "🎭", "🎪", "🎯", "🎲", "🎸", "🎹",
        "🏀", "⚽", "🏈", "🎾", "🎱", "🎳", "🏐", "🏉",
        "🍕", "🍔", "🍟", "🌭", "🍿", "🧁", "🍩", "🍪",
        "🌮", "🌯", "🥙", "🥗", "🍝", "🍜", "🍲", "🍱",
        "🦁", "🐯", "🐻", "🐼", "🐨", "🐸", "🐵", "🐔",
        "🌺", "🌻", "🌷", "🌹", "🏵️", "🌸", "💐", "🌼"
    };

    public GameService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GameViewModel> CreateNewGameAsync(string userId, DifficultyLevel difficulty)
    {
        var gridSize = GetGridSizeForDifficulty(difficulty);
        var totalPairs = (gridSize * gridSize) / 2;

        var gameSession = new GameSession
        {
            UserId = userId,
            Difficulty = difficulty,
            StartTime = DateTime.UtcNow,
            TotalMatches = totalPairs,
            MatchesFound = 0,
            Moves = 0,
            IsCompleted = false
        };

        _context.GameSessions.Add(gameSession);
        await _context.SaveChangesAsync();

        // Generate shuffled cards
        var cards = GenerateCards(gameSession.Id, totalPairs);
        _context.Cards.AddRange(cards);
        await _context.SaveChangesAsync();

        return MapToViewModel(gameSession, cards);
    }

    public async Task<GameViewModel?> GetGameAsync(int gameSessionId)
    {
        var gameSession = await _context.GameSessions
            .Include(g => g.Cards)
            .FirstOrDefaultAsync(g => g.Id == gameSessionId);

        if (gameSession == null)
            return null;

        return MapToViewModel(gameSession, gameSession.Cards.ToList());
    }

    public async Task<bool> RevealCardAsync(int gameSessionId, int cardId)
    {
        var card = await _context.Cards
            .FirstOrDefaultAsync(c => c.Id == cardId && c.GameSessionId == gameSessionId);

        if (card == null || card.IsMatched)
            return false;

        card.IsRevealed = !card.IsRevealed;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<GameViewModel> UpdateGameStateAsync(int gameSessionId, int matchesFound, double elapsedTime, int moves)
    {
        var gameSession = await _context.GameSessions
            .Include(g => g.Cards)
            .FirstOrDefaultAsync(g => g.Id == gameSessionId);

        if (gameSession == null)
            throw new InvalidOperationException("Game session not found");

        gameSession.MatchesFound = matchesFound;
        gameSession.ElapsedTime = elapsedTime;
        gameSession.Moves = moves;

        await _context.SaveChangesAsync();

        return MapToViewModel(gameSession, gameSession.Cards.ToList());
    }

    public async Task<bool> CompleteGameAsync(int gameSessionId)
    {
        var gameSession = await _context.GameSessions
            .Include(g => g.User)
            .FirstOrDefaultAsync(g => g.Id == gameSessionId);

        if (gameSession == null)
            return false;

        gameSession.IsCompleted = true;
        gameSession.EndTime = DateTime.UtcNow;

        // Calculate score based on time and moves
        gameSession.Score = CalculateScore(gameSession.ElapsedTime, gameSession.Moves, gameSession.Difficulty);

        // Update user statistics
        gameSession.User.GamesPlayed++;
        gameSession.User.GamesWon++;

        if (gameSession.User.BestTime == 0 || gameSession.ElapsedTime < gameSession.User.BestTime)
        {
            gameSession.User.BestTime = gameSession.ElapsedTime;
        }

        // Check if this is a leaderboard-worthy score
        var existingEntry = await _context.LeaderboardEntries
            .FirstOrDefaultAsync(l => l.UserId == gameSession.UserId && l.Difficulty == gameSession.Difficulty);

        if (existingEntry == null || gameSession.Score > existingEntry.Score)
        {
            if (existingEntry != null)
            {
                _context.LeaderboardEntries.Remove(existingEntry);
            }

            _context.LeaderboardEntries.Add(new LeaderboardEntry
            {
                UserId = gameSession.UserId,
                Difficulty = gameSession.Difficulty,
                BestTime = gameSession.ElapsedTime,
                Score = gameSession.Score,
                Moves = gameSession.Moves,
                AchievedDate = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<GameStatistics> GetUserStatisticsAsync(string userId)
    {
        var gameSessions = await _context.GameSessions
            .Where(g => g.UserId == userId)
            .ToListAsync();

        var completedGames = gameSessions.Where(g => g.IsCompleted).ToList();

        var stats = new GameStatistics
        {
            TotalGames = gameSessions.Count,
            CompletedGames = completedGames.Count,
            AverageTime = completedGames.Any() ? completedGames.Average(g => g.ElapsedTime) : 0,
            BestTime = completedGames.Any() ? completedGames.Min(g => g.ElapsedTime) : 0,
            TotalMoves = completedGames.Sum(g => g.Moves),
            AverageMoves = completedGames.Any() ? completedGames.Average(g => g.Moves) : 0,
            GamesByDifficulty = gameSessions
                .GroupBy(g => g.Difficulty)
                .ToDictionary(g => g.Key, g => g.Count())
        };

        return stats;
    }

    public int GetGridSizeForDifficulty(DifficultyLevel difficulty)
    {
        return difficulty switch
        {
            DifficultyLevel.Easy => 4,
            DifficultyLevel.Medium => 6,
            DifficultyLevel.Hard => 8,
            DifficultyLevel.Expert => 10,
            _ => 4
        };
    }

    private List<Card> GenerateCards(int gameSessionId, int totalPairs)
    {
        var random = new Random();
        var selectedSymbols = EmojiSymbols.OrderBy(_ => random.Next()).Take(totalPairs).ToList();

        var symbols = new List<string>();
        foreach (var symbol in selectedSymbols)
        {
            symbols.Add(symbol);
            symbols.Add(symbol);
        }

        // Shuffle symbols
        symbols = symbols.OrderBy(_ => random.Next()).ToList();

        var cards = new List<Card>();
        for (int i = 0; i < symbols.Count; i++)
        {
            var pairId = selectedSymbols.IndexOf(symbols[i]);
            cards.Add(new Card
            {
                GameSessionId = gameSessionId,
                Symbol = symbols[i],
                Position = i,
                IsMatched = false,
                IsRevealed = false,
                PairId = pairId
            });
        }

        return cards;
    }

    private int CalculateScore(double elapsedTime, int moves, DifficultyLevel difficulty)
    {
        // Base score based on difficulty
        int baseScore = difficulty switch
        {
            DifficultyLevel.Easy => 1000,
            DifficultyLevel.Medium => 2000,
            DifficultyLevel.Hard => 3000,
            DifficultyLevel.Expert => 5000,
            _ => 1000
        };

        // Time bonus (faster = more points)
        int timeBonus = Math.Max(0, (int)(baseScore - (elapsedTime * 10)));

        // Move penalty (fewer moves = more points)
        int movePenalty = moves * 5;

        return Math.Max(100, baseScore + timeBonus - movePenalty);
    }

    private GameViewModel MapToViewModel(GameSession gameSession, List<Card> cards)
    {
        return new GameViewModel
        {
            GameSessionId = gameSession.Id,
            Difficulty = gameSession.Difficulty,
            Cards = cards.Select(c => new CardViewModel
            {
                Id = c.Id,
                Symbol = c.Symbol,
                Position = c.Position,
                IsMatched = c.IsMatched,
                IsRevealed = c.IsRevealed,
                PairId = c.PairId
            }).ToList(),
            ElapsedTime = gameSession.ElapsedTime,
            MatchesFound = gameSession.MatchesFound,
            TotalMatches = gameSession.TotalMatches,
            Moves = gameSession.Moves,
            GridSize = GetGridSizeForDifficulty(gameSession.Difficulty),
            IsCompleted = gameSession.IsCompleted
        };
    }
}
