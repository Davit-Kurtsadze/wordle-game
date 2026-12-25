using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Wordle.Application.Interfaces;
using Wordle.Domain.Entities;
using Wordle.Infrastructure.Data;

namespace Wordle.Infrastructure.Services
{
    public class GameService : IGameService
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private readonly List<string> _words = ["APPLE", "MOUSE", "TRAIN", "HOUSE", "TABLE"];

        public GameService(AppDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
            {
                throw new Exception("User not authenticated");
            }
            return int.Parse(userIdClaim);
        }

        public async Task<Game> StartGameAsync()
        {
            int userId = GetCurrentUserId();
            var random = new Random();

            var game = new Game
            {
                TargetWord = _words[random.Next(_words.Count)],
                UserId = userId,
                StartDate = DateTime.UtcNow,
                Attempts = 0,
                IsWin = false
            };

            _context.Games.Add(game);
            await _context.SaveChangesAsync();
            return game;
        }

        public async Task<object> GuessWordAsync(int gameId, string word)
        {
            int userId = GetCurrentUserId();

            var game = await _context.Games
                .Include(x => x.Guesses)
                .FirstOrDefaultAsync(x => x.Id == gameId && x.UserId == userId);

            if (game == null)
                throw new Exception("Game not found or access denied");

            if (game.Attempts >= 6 || game.IsWin)
                throw new Exception("Game is already finished");

            word = word.ToUpper();

            if (word.Length != 5)
                throw new Exception("Word must be 5 letters");

            List<string> result = [];
            for (int i = 0; i < 5; i++)
            {
                if (word[i] == game.TargetWord[i])
                    result.Add("correct");
                else if (game.TargetWord.Contains(word[i]))
                    result.Add("present");
                else
                    result.Add("absent");
            }

            game.Attempts++;

            if (word == game.TargetWord)
            {
                game.IsWin = true;
                game.EndDate = DateTime.UtcNow;
                await UpdateStatisticsAsync(userId, true, game.Attempts);
            }
            else if (game.Attempts == 6)
            {
                game.EndDate = DateTime.UtcNow;
                await UpdateStatisticsAsync(userId, false, game.Attempts);
            }

            _context.Guesses.Add(new Guess
            {
                GameId = game.Id,
                Word = word,
                GuessNumber = game.Attempts,
                GuessResult = string.Join(",", result)
            });

            await _context.SaveChangesAsync();

            return new
            {
                result,
                attemptsLeft = 6 - game.Attempts,
                game.IsWin
            };
        }

        private async Task UpdateStatisticsAsync(int userId, bool isWin, int attempts)
        {
            var stats = await _context.Statistics.FirstOrDefaultAsync(s => s.UserId == userId);
            if (stats == null)
            {
                stats = new Statistic { UserId = userId };
                _context.Statistics.Add(stats);
            }

            stats.GamesPlayed++;

            if (isWin)
            {
                stats.Wins++;
                stats.CurrentStreak++;
                if (stats.CurrentStreak > stats.MaxStreak)
                {
                    stats.MaxStreak = stats.CurrentStreak;
                }

                // ქულების დათვლა: ნაკლებ მცდელობაზე მეტი ქულა
                int points = attempts switch
                {
                    1 => 100,
                    2 => 80,
                    3 => 60,
                    4 => 40,
                    5 => 20,
                    _ => 10
                };
                stats.TotalPoints += points;
            }
            else
            {
                stats.CurrentStreak = 0; 
            }
        }

        public async Task<Statistic> GetUserStatisticsAsync()
        {
            int userId = GetCurrentUserId();
            var stats = await _context.Statistics.FirstOrDefaultAsync(s => s.UserId == userId);

            if (stats == null)
            {
                stats = new Statistic { UserId = userId };
                _context.Statistics.Add(stats);
                await _context.SaveChangesAsync();
            }
            return stats;
        }

        public async Task<IEnumerable<Game>> GetUserGamesAsync()
        {
            int userId = GetCurrentUserId();
            return await _context.Games
                .Include(g => g.Guesses)
                .Where(g => g.UserId == userId)
                .ToListAsync();
        }

        public async Task<Game?> GetGameByIdAsync(int gameId)
        {
            int userId = GetCurrentUserId();
            return await _context.Games
                .Include(g => g.Guesses)
                .FirstOrDefaultAsync(g => g.Id == gameId && g.UserId == userId);
        }
    }
}