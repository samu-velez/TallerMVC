namespace MemoryGame.Web.Data.Entities
{
    public class ScoreCalculator : IScoreCalculator
    {
        public int CalculateBaseScore(int pairsMatched, int combo)
        {
            return (pairsMatched * 100) + (combo * 50);
        }

        public int CalculateBonus(int timeInSeconds)
        {
            if (timeInSeconds == 0) return 0;
            return 5000 / timeInSeconds;
        }
    }
}
