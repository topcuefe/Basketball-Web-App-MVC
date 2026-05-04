namespace Euroleague_Uygulaması.Models
{
    public class Player
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int JerseyNumber { get; set; }
        public int TeamID { get; set; }
        public Team Team { get; set; }

    }
}
