using System.ComponentModel;

namespace FootBallManager.Data
{
    public class Player
    {
        public int Id {  get; set; }
        public string Name { get; set; }=string.Empty;

        public Nationality? Nationality { get; set; }

     
        public int NationalityId { get; set; }
        public int Age { get; set; }
        public int Height { get; set; }
        public int Weight { get; set; }

        public List<PlayerContract> PlayerContracts { get; set; } = new List<PlayerContract>();

        public List<Position> Positions { get; set; } = new List<Position>();




    }
}
