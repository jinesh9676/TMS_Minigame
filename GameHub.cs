using Microsoft.AspNet.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using TMS.Models;

namespace TMS.Hubs
{
    public class GameHub : Hub<IGameClient>
    {
        private readonly TmsContext _db = new TmsContext();
        private static readonly object RoundLock = new object();
        private static readonly List<string> SampleClues = new List<string>
        {
            "I run on rails and whistle loud — find the station named after a king.",
            "I move on two wheels and often share cycling lanes.",
            "Find the bus stop near the post office — take a selfie of it.",
            "I'm faster than a car and can fly — name the nearest airport code."
        };

        // ✅ Start a new round
        public void StartRound()
        {
            lock (RoundLock)
            {
                var round = new GameRound
                {
                    StartTime = DateTime.UtcNow,
                    Clue = SampleClues[new Random().Next(SampleClues.Count)]
                };
                _db.GameRounds.Add(round);
                _db.SaveChanges();

                Clients.All.showClue(round.Clue, round.GameRoundId);
                UpdateLeaderboardToAll();
            }
        }

        // ✅ Submit an answer
        public void SubmitAnswer(int roundId, string playerName, string answer)
        {
            if (string.IsNullOrWhiteSpace(playerName))
            {
                Clients.Caller.ShowResult("Enter a player name first.");
                return;
            }

            bool correct = !string.IsNullOrWhiteSpace(answer) && answer.Trim().Length > 3;

            // find or create player
            var player = _db.Players.FirstOrDefault(p => p.PlayerName == playerName);
            if (player == null)
            {
                player = new Player
                {
                    PlayerName = playerName,
                    Score = 0,
                    LastActive = DateTime.UtcNow
                };
                _db.Players.Add(player);
                _db.SaveChanges();
            }

            int awarded = correct ? 10 : 0;
            if (awarded > 0)
            {
                player.Score += awarded;
                player.LastActive = DateTime.UtcNow;
                _db.Entry(player).State = System.Data.Entity.EntityState.Modified;
            }

            var hist = new ScoreHistory
            {
                PlayerId = player.PlayerId,
                RoundId = roundId,
                Score = awarded
            };
            _db.ScoreHistory.Add(hist);
            _db.SaveChanges();

            if (awarded > 0)
                Clients.All.ShowResult($"{playerName} earned {awarded} points! ({answer})");
            else
                Clients.Caller.ShowResult("Incorrect answer. Try another clue!");

            UpdateLeaderboardToAll();
        }

        private void UpdateLeaderboardToAll()
        {
            var top = _db.Players
                         .OrderByDescending(p => p.Score)
                         .Take(10)
                         .Select(p => $"{p.PlayerName} — {p.Score}")
                         .ToList();

            Clients.All.updateLeaderboard(top);
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing) _db?.Dispose();
        }
    }
}
