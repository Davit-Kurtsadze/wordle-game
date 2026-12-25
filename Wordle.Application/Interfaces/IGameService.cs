using System.Collections.Generic;
using System.Threading.Tasks;
using Wordle.Domain.Entities;

namespace Wordle.Application.Interfaces
{
    public interface IGameService
    {
        Task<Game> StartGameAsync();
        Task<object> GuessWordAsync(int gameId, string word);

        Task<Statistic> GetUserStatisticsAsync();
        Task<IEnumerable<Game>> GetUserGamesAsync();
        Task<Game?> GetGameByIdAsync(int gameId);
    }
}