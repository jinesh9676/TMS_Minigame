using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TMS.Models
{
    public class LeaderboardEntry
    {
        
        public DateTime Date { get; set; }   // ✅ stored as DateTime
        public string Player { get; set; }
        public int Score { get; set; }
    }
}
