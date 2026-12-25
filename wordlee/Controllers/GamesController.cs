using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Wordle.Application.Interfaces;

namespace wordlee.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private readonly IGameService _gameService;

        public GamesController(IGameService gameService)
        {
            _gameService = gameService;
        }

        [HttpPost("start")]
        public async Task<IActionResult> StartGame()
        {
            var game = await _gameService.StartGameAsync();
            return Ok(game);
        }

        [HttpPost("{id}/guess")]
        public async Task<IActionResult> Guess(int id, [FromBody] string word)
        {
            var result = await _gameService.GuessWordAsync(id, word);
            return Ok(result);
        }

        // 1. GET /api/games
        [HttpGet]
        public async Task<IActionResult> GetMyGames()
        {
            var games = await _gameService.GetUserGamesAsync();
            return Ok(games);
        }

        // 2. GET /api/games/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetGameById(int id)
        {
            var game = await _gameService.GetGameByIdAsync(id);
            if (game == null)
                return NotFound("თამაში ვერ მოიძებნა ან არ გაქვთ წვდომა.");

            return Ok(game);
        }

        // 3. GET /api/statistics
        [HttpGet("/api/statistics")]
        public async Task<IActionResult> GetMyStatistics()
        {
            var stats = await _gameService.GetUserStatisticsAsync();
            return Ok(stats);
        }
    }
}