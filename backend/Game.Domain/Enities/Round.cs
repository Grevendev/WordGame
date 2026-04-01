using System;

namespace Game.Domain.Entities
{
  public class Round
  {
    public Guid Id { get; private set; }
    public int Number { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? EndedAt { get; private set; }

    public bool IsFinished => EndedAt.HasValue;

    public Round(int number)
    {
      Id = Guid.NewGuid();
      Number = number;
      StartedAt = DateTime.UtcNow;
    }

    public void EndRound()
    {
      if (IsFinished)
        throw new InvalidOperationException("Round already ended.");

      EndedAt = DateTime.UtcNow;
    }
  }
}
