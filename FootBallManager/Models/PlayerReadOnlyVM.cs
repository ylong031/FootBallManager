using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FootBallManager.Models
{
    public class PlayerReadOnlyVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

    
        public int Age { get; set; }

    
        public int Height { get; set; }

     
        public int Weight { get; set; }
  

        [DisplayName("Nationality")]
        public string SelectedNationality { get; set; }


        [DisplayName("Positions")]
        public List<string> SelectedPositions { get; set; } = new List<string>();


        public List<PlayerContractVM> PlayerContracts { get; set; } = new List<PlayerContractVM>();
    }
}
