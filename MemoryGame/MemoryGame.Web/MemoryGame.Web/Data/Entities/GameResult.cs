namespace MemoryGame.Web.Data.Entities
{
    public class GameResult
    {
        public GameDifficulty Difficulty { get; set; }
        public int Score { get; set; }
        public int TimeInSeconds { get; set; }
        public int Bonus { get; set; }
    }
}
