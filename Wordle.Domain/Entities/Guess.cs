using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wordle.Domain.Entities
{
    public class Guess
    {
        public int Id { get; set; }

        public int GameId { get; set; }

        public string Word { get; set; } = string.Empty;

        public int GuessNumber { get; set; }

        public string GuessResult { get; set; } = string.Empty;

        public Game Game { get; set; } = null!;
    }
}
