using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TMS.Models
{
    [Table("Player")]   // 👈 matches dbo.Player
    public class Player
    {
        internal object Name;

        public int PlayerId { get; set; }
        public string PlayerName { get; set; }
        public int Score { get; set; }
        public DateTime LastActive { get; set; }

        public virtual ICollection<ScoreHistory> ScoreHistory { get; set; }
    }
}