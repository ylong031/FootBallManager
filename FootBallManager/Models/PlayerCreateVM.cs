using FootBallManager.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FootBallManager.Models
{
    public class PlayerCreateVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        [Range(16, 100, ErrorMessage = "Age must be between 16 and 50.")]
        public int Age { get; set; }

        [Range(100, 250, ErrorMessage = "Height must be between 100 cm and 250 cm.")]
        public int Height { get; set; }

        [Range(30, 200, ErrorMessage = "Weight must be between 30 kg and 200 kg.")]
        public int Weight { get; set; }
        public SelectList? AllNationalities { get; set; }

        [DisplayName("Nationality")]
        public int SelectedNationalityId { get; set; }

        public List<PositionVM> AllPositions { get; set; } = new List<PositionVM>();

        public List<TeamVM> AllTeams { get; set; } = new List<TeamVM>();


        [MinLength(1, ErrorMessage = "Please select at least one position.")]
        public List<int> SelectedPositionsIds { get; set; }= new List<int>();

        [MinLength(1, ErrorMessage = "Please select at least one team.")]
        public List<int> SelectedTeamsIds { get; set; } = new List<int>();

        public List<PlayerContractVM> PlayerContracts { get; set; } = new List<PlayerContractVM>();
    }


}
