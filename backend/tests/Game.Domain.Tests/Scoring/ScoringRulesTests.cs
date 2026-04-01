using Game.Domain.Services;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Xunit;

namespace Game.Domain.Tests.Scoring
{
  public class ScoringRulesTests
  {
    private readonly ScoringRules _rules;

    public ScoringRulesTests()
    {
      _rules = new ScoringRules();
    }
    [Fact]
    public void ShortWord_ShouldGiveLowScore()
    {
      var score = _rules.CalculateScore("hej", difficulty: 1);

      Assert.Equal(3, score);
    }

    [Fact]
    public void LongerWord_ShouldGiveHigherScore()
    {
      var score = _rules.CalculateScore("bananer", difficulty: 1);

      Assert.Equal(7, score);
    }

    [Fact]
    public void DifficultyMultiplier_ShouldIncreaseScore()
    {
      var score = _rules.CalculateScore("test", difficulty: 3);

      Assert.Equal(12, score);
    }

    [Fact]
    public void EmptyWord_ShouldReturnZero()
    {
      var score = _rules.CalculateScore("", difficulty: 1);

      Assert.Equal(0, score);
    }

    [Fact]
    public void NullWord_ShouldReturnZero()
    {
      var score = _rules.CalculateScore(null, difficulty: 1)

      Assert.Equal(0, score);
    }

    [Fact]
    public void NegativeDifficulty_ShouldBeTreatedAsOne()
    {
      var score = _rules.CalculateScore("hej", difficulty: -5);

      Assert.Equal(3, score);
    }
  }
}