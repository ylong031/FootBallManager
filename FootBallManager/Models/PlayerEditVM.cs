namespace FootBallManager.Models
{
    public class PlayerEditVM:PlayerCreateVM
    {
        public List<int> OldSelectedPositionsIds { get; set; } = new List<int>();


        public List<int> OldSelectedTeamsIds { get; set; } = new List<int>();
    }
}
