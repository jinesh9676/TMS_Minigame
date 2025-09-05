using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TMS.Hubs
{
    public interface IGameClient
    {
        void showClue(string clue, int roundId);
        void showResult(string message);
        void ShowResult(string v);
        void updateLeaderboard(List<string> leaderboard);
    }
}