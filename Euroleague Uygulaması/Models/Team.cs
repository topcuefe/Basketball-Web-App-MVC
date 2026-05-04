using System.ComponentModel.DataAnnotations;

namespace Euroleague_Uygulaması.Models
{
    public class Team
    {
        public int ID { get; set; }
        public string TeamName { get; set; }
        public int CreatedYear { get; set; }
        public string CoachName { get; set; }
        public string? LogoUrl { get; set; }

        public ICollection<Player> Players { get; set; }

        public ICollection<Match> HomeMatches { get; set; }
        public ICollection<Match> AwayMatches { get; set; }
    }
}
