using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;

namespace TMS.Models
{
    [Table("GameRound")]   // 👈 matches dbo.GameRound
    public class GameRound
    {
        public int GameRoundId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int? WinnerId { get; set; }

        // Added for transport treasure hunt
        public string Clue { get; set; }
        public string Answer { get; set; }
        public virtual ICollection<ScoreHistory> ScoreHistory { get; set; }
    }
}