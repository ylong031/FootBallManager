namespace FootBallManager.Data
{
    public class PlayerContract
    {
        public int Id { get; set; }
        public int PlayerId { get; set; }
        public Player? Player { get; set; }
        public int TeamId { get; set; }
        public Team? Team { get; set; }

        public bool IsCurrent { get; set; }
        public int Salary { get; set; }
        public int JerseyNumber { get; set; }
    }
}
