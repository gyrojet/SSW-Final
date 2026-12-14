using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProjectDbStarter.Models
{
    public class TeamRegisterVm
    {
        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string TeamName { get; set; } = "";

        [Range(1, 5)]
        public int DivisionId { get; set; }

        public PlayerRegisterVm Player1 { get; set; } = new();
        public PlayerRegisterVm Player2 { get; set; } = new();
        public PlayerRegisterVm Player3 { get; set; } = new();
        public PlayerRegisterVm Player4 { get; set; } = new();
        public bool isTeamsListFull { get; set; } = false;
        public IEnumerable<SelectListItem> DivisionOptions { get; set; } = [];
    }
}