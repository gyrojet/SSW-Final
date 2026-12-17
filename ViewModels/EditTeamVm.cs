using System.ComponentModel.DataAnnotations;
using ProjectDbStarter.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProjectDbStarter.ViewModels
{
    public class EditTeamVm
    {
        [Required]
        public int TeamId { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string TeamName { get; set; } = "";
        [Required(ErrorMessage="Division is invalid.")]
        [Range(1, 5, ErrorMessage = "Division is invalid.")]
        public int DivisionId { get; set; }
        public bool RegistrationPaid { get; set; }
        public DateTime? PaymentDate { get; set; }
        public List<Player> Players { get; set; } = new List<Player>();
        public IEnumerable<SelectListItem> DivisionOptions { get; set; } = [];
        public bool isTeamsListFull {get; set;} = false;
    }
}