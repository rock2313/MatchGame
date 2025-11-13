# MatchGame - ASP.NET Core MVC

A sophisticated memory matching game built with ASP.NET Core 8.0 MVC, featuring user authentication, multiple difficulty levels, leaderboards, and comprehensive statistics tracking.

## Features

### Game Features
- **Multiple Difficulty Levels**
  - Easy: 4x4 grid (8 pairs)
  - Medium: 6x6 grid (18 pairs)
  - Hard: 8x8 grid (32 pairs)
  - Expert: 10x10 grid (50 pairs)

- **Interactive Gameplay**
  - Real-time card flipping animations
  - Timer tracking
  - Move counting
  - Score calculation based on time and moves

### User Features
- **Authentication System**
  - User registration and login
  - Secure password requirements
  - Profile management

- **Statistics Tracking**
  - Total games played
  - Games completed
  - Win rate
  - Best times
  - Average performance metrics
  - Games by difficulty breakdown

- **Global Leaderboards**
  - Top scores by difficulty
  - Filterable by game mode
  - Rank display with medals for top 3

## Technology Stack

- **Backend**
  - ASP.NET Core 8.0 MVC
  - Entity Framework Core 8.0
  - ASP.NET Core Identity
  - SQLite Database

- **Frontend**
  - Razor Pages
  - Bootstrap 5
  - Vanilla JavaScript
  - CSS3 with animations

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later

### Installation

1. Clone the repository
```bash
git clone <repository-url>
cd MatchGame/MatchGame.Web
```

2. Restore dependencies
```bash
dotnet restore
```

3. Run the application
```bash
dotnet run
```

4. Navigate to `https://localhost:5001` or `http://localhost:5000`

### First Time Setup
1. Register a new account
2. Choose your difficulty level
3. Start playing!

## Project Structure

```
MatchGame.Web/
├── Controllers/          # MVC Controllers
├── Data/                # Database context
├── Models/              # Data models and ViewModels
├── Services/            # Business logic services
├── Views/               # Razor views
├── wwwroot/             # Static files (CSS, JS)
│   ├── css/
│   └── js/
├── Program.cs           # Application entry point
└── appsettings.json     # Configuration
```

## Key Components

### Models
- **ApplicationUser**: Extended Identity user with game statistics
- **GameSession**: Represents a single game instance
- **Card**: Individual card in the game grid
- **LeaderboardEntry**: High score records
- **DifficultyLevel**: Enum for game difficulties

### Services
- **GameService**: Manages game logic, card generation, and scoring
- **LeaderboardService**: Handles leaderboard queries and rankings

### Controllers
- **HomeController**: Landing page and general information
- **GameController**: Game creation, gameplay, and statistics
- **LeaderboardController**: Leaderboard display
- **AccountController**: User authentication and profiles

## Database Schema

The application uses Entity Framework Core with SQLite. The database is automatically created on first run with the following tables:
- AspNetUsers (Identity)
- GameSessions
- Cards
- LeaderboardEntries

## Configuration

### Connection String
Edit `appsettings.json` to change the database location:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=matchgame.db"
  }
}
```

### Identity Settings
Password requirements and other identity settings can be modified in `Program.cs`.

## Scoring System

The game uses a sophisticated scoring algorithm:
- Base score determined by difficulty level
- Time bonus: Faster completion = higher score
- Move penalty: Fewer moves = higher score
- Minimum score: 100 points

## Future Enhancements

Potential features to add:
- [ ] Multiplayer mode
- [ ] Custom emoji sets
- [ ] Daily challenges
- [ ] Achievement system
- [ ] Social features (friend challenges)
- [ ] Mobile app version
- [ ] Sound effects and music
- [ ] Themes and customization

## License

This project is open source and available under the MIT License.

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.
