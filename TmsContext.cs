using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace TMS.Models
{
    public class TmsContext : DbContext
    {
        // name must match connection string name in web.config
        public TmsContext() : base("name=TMSConnection")
        {
        }

        public DbSet<Player> Players { get; set; }
        public DbSet<GameRound> GameRounds { get; set; }
        public DbSet<ScoreHistory> ScoreHistory { get; set; }
    }
}
