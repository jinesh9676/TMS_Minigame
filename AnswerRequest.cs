using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TMS.Models
{
    public class AnswerRequest
    {
        public string Player { get; set; }
        public int ClueId { get; set; }
        public string Answer { get; set; }
    }
}