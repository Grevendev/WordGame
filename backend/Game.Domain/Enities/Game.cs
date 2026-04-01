using Game.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Game.Domain.Entities
{
  public class Game
  {
    private readonly List<Guid> _players = new();
    private readonly List<Round> _rounds = new();

    public Guid Id { get; private set; }
    public GameStatus Status { get; private set; }
    public Language Language { get; private set; }
    public IReadOnlyCollection<Guid> Players => _players.AsReadOnly();
    public IReadOnlyCollection<Round> Rounds => _rounds.AsReadOnly();

    public Game(Language language)
    {
      Id = Guid.NewGuid();
      Language = language;
      Status = GameStatus.Pending;
    }

    public void AddPlayer(Guid userId)
    {
      if (Status != GameStatus.Pending)
        throw new InvalidOperationException("Cannot join a game that has already started.");

      if (!_players.Contains(userId))
        _players.Add(userId);
    }
    public Round StartGame()
    {
      if (Status != GameStatus.Pending)
        throw new InvalidOperationException("Game already started.");

      Status = GameStatus.Active;

      var round = new Round(1);
      _rounds.Add(round);

      return round;
    }

    public void FinishGame()
    {
      if (Status != GameStatus.Active)
        throw new InvalidOperationException("Game is not active.");

      Status = GameStatus.Finished;
    }

    public Round StartNextRound()
    {
      if (Status != GameStatus.Active)
        throw new InvalidOperationException("Game must be active to start a new round.");

      var nextNumber = _rounds.Count + 1;
      var round = new Round(nextNumber);

      _rounds.Add(round);
      return round;
    }
  }
}