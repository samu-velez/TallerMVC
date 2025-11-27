namespace MemoryGame.Web.Data.Entities
{
    public class MemoryGameService
    {
        private readonly IScoreCalculator _scoreCalculator;
        private readonly Dictionary<GameDifficulty, int> _bestScores;

        public MemoryGameService(IScoreCalculator scoreCalculator)
        {
            _scoreCalculator = scoreCalculator;
            _bestScores = new Dictionary<GameDifficulty, int>();
        }

        public GameResult CalculateResult(GameDifficulty difficulty, int pairsMatched, int combo, int time)
        {
            var baseScore = _scoreCalculator.CalculateBaseScore(pairsMatched, combo);
            var bonus = _scoreCalculator.CalculateBonus(time);
            var total = baseScore + bonus;

            if (!_bestScores.ContainsKey(difficulty) || total > _bestScores[difficulty])
                _bestScores[difficulty] = total;

            return new GameResult
            {
                Difficulty = difficulty,
                Score = total,
                Bonus = bonus,
                TimeInSeconds = time
            };
        }

        public int GetBestScore(GameDifficulty difficulty)
        {
            return _bestScores.TryGetValue(difficulty, out var score) ? score : 0;
        }
    }
}
