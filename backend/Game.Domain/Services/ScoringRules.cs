namespace Game.Domain.Services
{
  public interface IScoringRules
  {
    int CalculateScore(string word, int difficulty);
  }

  public class ScoringRules : IScoringRules
  {
    public int CalculateScore(string word, difficulty)
    {
      if (string.IsNullOrWhiteSpace(word))
        return 0;

      if (difficulty < 1)
        difficulty = 1;

      return word.Length * difficulty;
    }
  }
}