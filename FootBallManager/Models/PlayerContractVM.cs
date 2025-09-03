using FootBallManager.Data;
using System.ComponentModel.DataAnnotations;

namespace FootBallManager.Models
{
    public class PlayerContractVM
    {
        public int Id { get; set; }

        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;

        public bool IsCurrent { get; set; }

        [Range(100, 1000000, ErrorMessage = "Salary must be between 100 to 1000000.")]
        public int Salary { get; set; }

        [Range(1, 99, ErrorMessage = "Jersey number must be between 1 and 99.")]
        public int JerseyNumber { get; set; }
    }
}