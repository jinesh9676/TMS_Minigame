using System;
using System.Collections.Generic;
using System.Linq;
using TMS.Models;

namespace TMS.Server
{
    public class GameService
    {
        private readonly TmsContext _db;

        public GameService()
        {
            _db = new TmsContext();
        }

        public GameRound CreateRound(string clue, string answer)
        {
            var round = new GameRound
            {
                Clue = clue,
                Answer = answer,
                StartTime = DateTime.Now
            };
            _db.GameRounds.Add(round);
            _db.SaveChanges();
            return round;
        }

        public bool ValidateAnswer(int roundId, string submittedAnswer)
        {
            var round = _db.GameRounds.Find(roundId);
            if (round == null) return false;
            return round.Answer.Equals(submittedAnswer, StringComparison.OrdinalIgnoreCase);
        }

        public void AwardPoints(int playerId, int roundId, int score)
        {
            var history = new ScoreHistory
            {
                PlayerId = playerId,
                RoundId = roundId,
                Score = score
            };
            _db.ScoreHistory.Add(history);
            _db.SaveChanges();
        }

        // ✅ Fixed with .AsEnumerable()
        public List<(string PlayerName, int TotalScore)> GetLeaderboard()
        {
            return _db.ScoreHistory
                .GroupBy(s => s.PlayerId)
                .Select(g => new
                {
                    PlayerName = g.FirstOrDefault().Player.PlayerName,
                    TotalScore = g.Sum(x => x.Score)
                })
                .OrderByDescending(x => x.TotalScore)
                .AsEnumerable() // switch to LINQ-to-Objects before tuples
                .Select(x => (x.PlayerName, x.TotalScore))
                .ToList();
        }
    }
}
