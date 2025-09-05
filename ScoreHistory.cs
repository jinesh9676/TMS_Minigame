using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;

namespace TMS.Models
{
    [Table("ScoreHistory")]   // 👈 matches dbo.ScoreHistory
    public class ScoreHistory
    {
        public int ScoreHistoryId { get; set; }
        public int PlayerId { get; set; }
        public int RoundId { get; set; }
        public int Score { get; set; }
        public DateTime Timestamp { get; set; }


        public virtual Player Player { get; set; }
        public virtual GameRound GameRound { get; set; }
        public object PlayerName { get; internal set; }
    }
}
