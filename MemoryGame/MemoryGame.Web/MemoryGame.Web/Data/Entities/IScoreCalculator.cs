namespace MemoryGame.Web.Data.Entities
{
    public interface IScoreCalculator
    {
        int CalculateBaseScore(int pairsMatched, int combo);
        int CalculateBonus(int timeInSeconds);
    }
}
