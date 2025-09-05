using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace TransportTreasureHunt.Controllers
{
    public class GameController : ApiController
    {
        // All 50 transport-related clues
        public static List<Clue> Clues = new List<Clue>
        {
            new Clue { Id = 1, Question = "I am a moped scooter commonly seen in Anna Nagar, Chennai, Tamil Nadu — what am I?", Answers = new[] { "scooter", "moped" } },
            new Clue { Id = 2, Question = "I am a yellow and black auto-rickshaw waiting outside Dadar Railway Station, Mumbai, Maharashtra — what am I?", Answers = new[] { "auto", "auto rickshaw", "rickshaw" } },
            new Clue { Id = 3, Question = "I am the metro service running through Connaught Place, New Delhi, Delhi — what am I?", Answers = new[] { "delhi metro", "metro" } },
            new Clue { Id = 4, Question = "I connect Vashi in Navi Mumbai, Maharashtra to Pune City, Maharashtra via expressway — what am I?", Answers = new[] { "mumbai pune expressway", "expressway" } },
            new Clue { Id = 5, Question = "I am the Kempegowda International Airport located in Devanahalli, Bengaluru, Karnataka — what am I?", Answers = new[] { "kempegowda international airport", "bengaluru airport" } },
            new Clue { Id = 6, Question = "I am the iconic yellow taxi seen near Howrah Bridge, Kolkata, West Bengal — what am I?", Answers = new[] { "kolkata taxi", "yellow taxi" } },
            new Clue { Id = 7, Question = "I am a passenger train connecting Secunderabad in Hyderabad, Telangana with Chennai Central in Chennai, Tamil Nadu — what am I?", Answers = new[] { "chennai hyderabad train", "train" } },
            new Clue { Id = 8, Question = "I am the Visakhapatnam Port located in Visakhapatnam City, Andhra Pradesh — what am I?", Answers = new[] { "visakhapatnam port", "vizag port" } },
            new Clue { Id = 9, Question = "I am the upcoming Mumbai–Ahmedabad Bullet Train project connecting Bandra Kurla Complex in Mumbai, Maharashtra with Sabarmati in Ahmedabad, Gujarat — what am I?", Answers = new[] { "mumbai ahmedabad bullet train", "bullet train" } },
            new Clue { Id = 10, Question = "I am the Hyderabad Metro serving the HITEC City area in Hyderabad, Telangana — what am I?", Answers = new[] { "hyderabad metro", "metro" } },
            new Clue { Id = 11, Question = "I am the Chennai International Airport located in Meenambakkam, Chennai, Tamil Nadu — what am I?", Answers = new[] { "chennai international airport", "chennai airport" } },
            new Clue { Id = 12, Question = "I am the Cochin Port located on Willingdon Island, Kochi, Kerala — what am I?", Answers = new[] { "cochin port", "kochi port" } },
            new Clue { Id = 13, Question = "I am the Namma Metro operating near MG Road, Bengaluru, Karnataka — what am I?", Answers = new[] { "namma metro", "bengaluru metro" } },
            new Clue { Id = 14, Question = "I am the Rajiv Gandhi International Airport located in Shamshabad, Hyderabad, Telangana — what am I?", Answers = new[] { "rajiv gandhi international airport", "hyderabad airport" } },
            new Clue { Id = 15, Question = "I am the longest railway platform located at Gorakhpur Railway Station, Gorakhpur, Uttar Pradesh — what am I?", Answers = new[] { "gorakhpur railway station", "gorakhpur station" } },
            new Clue { Id = 16, Question = "I am the Yamuna Expressway connecting Greater Noida, Uttar Pradesh to Agra, Uttar Pradesh — what am I?", Answers = new[] { "yamuna expressway", "agra expressway" } },
            new Clue { Id = 17, Question = "I am the Bandra–Worli Sea Link located in Mumbai, Maharashtra — what am I?", Answers = new[] { "bandra worli sea link", "sea link" } },
            new Clue { Id = 18, Question = "I am the Jaipur Metro operating near Mansarovar, Jaipur, Rajasthan — what am I?", Answers = new[] { "jaipur metro", "metro" } },
            new Clue { Id = 19, Question = "I am the Chhatrapati Shivaji Maharaj Terminus located in Fort, Mumbai, Maharashtra — what am I?", Answers = new[] { "chhatrapati shivaji maharaj terminus", "cst station", "vt station" } },
            new Clue { Id = 20, Question = "I am the Lokpriya Gopinath Bordoloi International Airport located in Borjhar, Guwahati, Assam — what am I?", Answers = new[] { "guwahati airport", "lokpriya gopinath bordoloi international airport" } },
            new Clue { Id = 21, Question = "I am the Delhi Transport Corporation bus stop at Karol Bagh, New Delhi, Delhi — what am I?", Answers = new[] { "dtc bus stop", "delhi bus stop" } },
            new Clue { Id = 22, Question = "I am the KSR Bengaluru City Railway Station located in Majestic, Bengaluru, Karnataka — what am I?", Answers = new[] { "ksr bengaluru railway station", "majestic railway station" } },
            new Clue { Id = 23, Question = "I am the Biju Patnaik International Airport located in Bhubaneswar, Odisha — what am I?", Answers = new[] { "biju patnaik international airport", "bhubaneswar airport" } },
            new Clue { Id = 24, Question = "I am the Ahmedabad Metro operating near Sabarmati, Ahmedabad, Gujarat — what am I?", Answers = new[] { "ahmedabad metro", "metro" } },
            new Clue { Id = 25, Question = "I am the Ernakulam Junction Railway Station located in Kochi, Kerala — what am I?", Answers = new[] { "ernakulam junction railway station", "ernakulam station" } },
            new Clue { Id = 26, Question = "I am the Pune Metro operating in Shivajinagar, Pune, Maharashtra — what am I?", Answers = new[] { "pune metro", "metro" } },
            new Clue { Id = 27, Question = "I am the Sardar Vallabhbhai Patel International Airport located in Hansol, Ahmedabad, Gujarat — what am I?", Answers = new[] { "sardar vallabhbhai patel international airport", "ahmedabad airport" } },
            new Clue { Id = 28, Question = "I am the Howrah Junction Railway Station located in Howrah, Kolkata, West Bengal — what am I?", Answers = new[] { "howrah junction", "howrah railway station" } },
            new Clue { Id = 29, Question = "I am the Lucknow Metro operating near Hazratganj, Lucknow, Uttar Pradesh — what am I?", Answers = new[] { "lucknow metro", "metro" } },
            new Clue { Id = 30, Question = "I am the Sri Guru Ram Dass Jee International Airport located in Amritsar, Punjab — what am I?", Answers = new[] { "sri guru ram dass jee international airport", "amritsar airport" } },
            new Clue { Id = 31, Question = "I am the Patna Junction Railway Station located in Patna, Bihar — what am I?", Answers = new[] { "patna junction", "patna railway station" } },
            new Clue { Id = 32, Question = "I am the Indira Gandhi International Airport located in Palam, New Delhi, Delhi — what am I?", Answers = new[] { "indira gandhi international airport", "delhi airport" } },
            new Clue { Id = 33, Question = "I am the Nagpur Metro operating near Sitabuldi, Nagpur, Maharashtra — what am I?", Answers = new[] { "nagpur metro", "metro" } },
            new Clue { Id = 34, Question = "I am the Netaji Subhas Chandra Bose International Airport located in Dum Dum, Kolkata, West Bengal — what am I?", Answers = new[] { "netaji subhas chandra bose international airport", "kolkata airport" } },
            new Clue { Id = 35, Question = "I am the Secunderabad Railway Station located in Secunderabad, Telangana — what am I?", Answers = new[] { "secunderabad railway station", "secunderabad station" } },
            new Clue { Id = 36, Question = "I am the Ranchi Airport located in Hinoo, Ranchi, Jharkhand — what am I?", Answers = new[] { "ranchi airport", "birsa munda airport" } },
            new Clue { Id = 37, Question = "I am the Varanasi Junction Railway Station located in Varanasi, Uttar Pradesh — what am I?", Answers = new[] { "varanasi junction", "varanasi railway station" } },
            new Clue { Id = 38, Question = "I am the Vijayawada Railway Station located in Vijayawada, Andhra Pradesh — what am I?", Answers = new[] { "vijayawada railway station", "vijayawada junction" } },
            new Clue { Id = 39, Question = "I am the Surat Airport located in Magdalla, Surat, Gujarat — what am I?", Answers = new[] { "surat airport" } },
            new Clue { Id = 40, Question = "I am the Bhavnagar Port located in Bhavnagar, Gujarat — what am I?", Answers = new[] { "bhavnagar port" } },
            new Clue { Id = 41, Question = "I am the Kanpur Central Railway Station located in Kanpur, Uttar Pradesh — what am I?", Answers = new[] { "kanpur central", "kanpur railway station" } },
            new Clue { Id = 42, Question = "I am the Thiruvananthapuram International Airport located in Shanghumugham, Kerala — what am I?", Answers = new[] { "thiruvananthapuram international airport", "trivandrum airport" } },
            new Clue { Id = 43, Question = "I am the Madgaon Railway Station located in Margao, Goa — what am I?", Answers = new[] { "madgaon railway station", "margao station" } },
            new Clue { Id = 44, Question = "I am the Gwalior Airport located in Maharajpura, Gwalior, Madhya Pradesh — what am I?", Answers = new[] { "gwalior airport", "rajmata vijaya raje scindia airport" } },
            new Clue { Id = 45, Question = "I am the Bhopal Junction Railway Station located in Bhopal, Madhya Pradesh — what am I?", Answers = new[] { "bhopal junction", "bhopal railway station" } },
            new Clue { Id = 46, Question = "I am the Pune International Airport located in Lohegaon, Pune, Maharashtra — what am I?", Answers = new[] { "pune international airport", "pune airport" } },
            new Clue { Id = 47, Question = "I am the Chandigarh International Airport located in Mohali, Punjab — what am I?", Answers = new[] { "chandigarh international airport", "chandigarh airport" } },
            new Clue { Id = 48, Question = "I am the Rameswaram Railway Station located in Rameswaram, Tamil Nadu — what am I?", Answers = new[] { "rameswaram railway station" } },
            new Clue { Id = 49, Question = "I am the Indore Junction Railway Station located in Indore, Madhya Pradesh — what am I?", Answers = new[] { "indore junction", "indore railway station" } },
            new Clue { Id = 50, Question = "I am the Lal Bahadur Shastri International Airport located in Babatpur, Varanasi, Uttar Pradesh — what am I?", Answers = new[] { "lal bahadur shastri international airport", "varanasi airport" } },
        };

        [HttpGet]
        [Route("api/game/start")]
        public IHttpActionResult Start(string player)
        {
            var rnd = new Random();
            var clue = Clues[rnd.Next(Clues.Count)];
            return Ok(new { clue.Id, clue.Question });
        }

        [HttpPost]
        [Route("api/game/submit")]
        public IHttpActionResult Submit([FromBody] AnswerRequest req)
        {
            var clue = Clues.FirstOrDefault(c => c.Id == req.ClueId);
            if (clue == null)
                return BadRequest("❌ Invalid clue id.");

            bool correct = clue.Answers.Any(a => a.Equals(req.Answer, StringComparison.OrdinalIgnoreCase));

            LeaderboardController.UpdateScore(req.Player, correct);

            return Ok(new
            {
                success = correct,
                message = correct ? "✅ Correct!" : "❌ Wrong!",
                correctAnswers = clue.Answers
            });
        }
    }

    public class Clue
    {
        public int Id { get; set; }
        public string Question { get; set; }
        public string[] Answers { get; set; }
    }

    public class AnswerRequest
    {
        public string Player { get; set; }
        public int ClueId { get; set; }
        public string Answer { get; set; }
    }
}
