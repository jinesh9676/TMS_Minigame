using System;
using System.Linq;
using System.Web.Http;
using TMS.Models;

namespace TransportTreasureHunt.Controllers
{
    public class LeaderboardController : ApiController
    {
        private readonly TmsContext db = new TmsContext();

        [HttpGet]
        [Route("api/leaderboard")]
        public IHttpActionResult Get()
        {
            // Leaderboard: sum of all scores per player
            var leaderboard = db.ScoreHistory
                .GroupBy(h => h.PlayerId)
                .Select(g => new
                {
                    Player = g.FirstOrDefault().Player.Name,
                    TotalScore = g.Sum(x => x.Score)
                })
                .OrderByDescending(x => x.TotalScore)
                .ToList();

            // History: full attempts
            var history = db.ScoreHistory
                .OrderByDescending(h => h.Timestamp)
                .Select(h => new
                {
                    h.ScoreHistoryId,
                    h.Score,
                    Date = h.Timestamp,
                    Player = h.Player.Name
                })
                .ToList();

            return Ok(new { Leaderboard = leaderboard, History = history });
        }

        // called by GameController when answer submitted
        public static void UpdateScore(string playerName, bool correct)
        {
            using (var db = new TmsContext())
            {
                var player = db.Players.FirstOrDefault(p => p.Name == playerName);
                if (player == null)
                {
                    // create player if not exists
                    player = new Player { Name = playerName };
                    db.Players.Add(player);
                    db.SaveChanges();
                }

                var entry = new ScoreHistory
                {
                    PlayerId = player.PlayerId,
                    RoundId = 0, // if you want, link to current GameRound
                    Score = correct ? 1 : 0,
                    Timestamp = DateTime.Now
                };

                db.ScoreHistory.Add(entry);
                db.SaveChanges();
            }
        }
    }
}
