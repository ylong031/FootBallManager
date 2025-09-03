namespace FootBallManager.Data
{
    public class Team
    {
        public string Name { get; set; } = string.Empty;
        public int Id { get; set; }

        public List<PlayerContract> PlayerContracts { get; set; } = new List<PlayerContract>();
    }
}
