namespace Euroleague_Uygulaması.Models
{
    public class Match
    {
        public int ID { get; set; }
        public int HomeTeamID { get; set; }
        public int AwayTeamID { get; set; }
        public int MatchWeek { get; set; } = 1;
        public DateTime MatchDate { get; set; }
        public int Q1HomeScore { get; set; }
        public int Q1AwayScore { get; set; }
        public int Q2HomeScore { get; set; }
        public int Q2AwayScore { get; set; }
        public int Q3HomeScore { get; set; }
        public int Q3AwayScore { get; set; }
        public int Q4HomeScore { get; set; }
        public int Q4AwayScore { get; set; }
        public int OTHomeScore { get; set; } = 0; // Uzatma - Ev Sahibi (Varsayılan 0)
        public int OTAwayScore { get; set; } = 0; // Uzatma - Deplasman (Varsayılan 0)
        public int HomeTeamScore { get; set; }
        public int AwayTeamScore { get; set; }
        public Team HomeTeam { get; set; }
        public Team AwayTeam { get; set; }

    }
}
