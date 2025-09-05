using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TMS.Models
{
    public class HistoryEntry
    {
        public string Player { get; set; }
        public int Score { get; set; }
        public DateTime Date { get; set; }
    }
}