using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wordle.Desktop
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
    }

    public class GameStartResponse
    {
        public int Id { get; set; }
        public string TargetWord { get; set; } = string.Empty;
    }

    public class GuessResponse
    {
        public System.Collections.Generic.List<string> Result { get; set; } = new();
        public int AttemptsLeft { get; set; }
        public bool IsWin { get; set; }
    }

    public class StatisticResponse
    {
        public int GamesPlayed { get; set; }
        public int Wins { get; set; }
        public int CurrentStreak { get; set; }
        public int MaxStreak { get; set; }
        public int TotalPoints { get; set; }
    }
}
