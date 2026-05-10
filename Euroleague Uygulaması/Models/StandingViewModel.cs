namespace Euroleague_Uygulaması.Models
{
    public class StandingViewModel
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public string LogoUrl { get; set; }
        public int Played { get; set; }         // Oynadığı Maç (O)
        public int Wins { get; set; }           // Galibiyet (G)
        public int Losses { get; set; }         // Mağlubiyet (M)
        public int PointsFor { get; set; }      // Atılan Sayı (A)
        public int PointsAgainst { get; set; }  // Yenilen Sayı (Y)
        public int PointDifference => PointsFor - PointsAgainst; // Averaj (AV)
    }
}
