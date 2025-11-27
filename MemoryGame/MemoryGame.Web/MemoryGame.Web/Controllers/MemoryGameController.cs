using MemoryGame.Web.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace MemoryGame.Web.Controllers
{
    public class MemoryGameController : Controller
    {
        private readonly MemoryGameService _gameService;

        public MemoryGameController()
        {
            _gameService = new MemoryGameService(new ScoreCalculator());
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CalculateScore(GameDifficulty difficulty, int pairsMatched, int combo, int time)
        {
            var result = _gameService.CalculateResult(difficulty, pairsMatched, combo, time);
            return Json(result);
        }

        [HttpGet]
        public IActionResult GetBestScore(GameDifficulty difficulty)
        {
            var best = _gameService.GetBestScore(difficulty);
            return Json(best);
        }
    }
}
