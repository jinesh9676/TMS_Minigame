using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TMS.Models
{
    public class Clue
    {
        public int Id { get; set; }
        public string Question { get; set; }
        public string[] Answers { get; set; }
    }
}