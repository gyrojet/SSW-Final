using ProjectDbStarter.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProjectDbStarter.ViewModels
{
    public class TeamDetailsVm
    {
        public Team Team { get; set; } = new Team();
        public IEnumerable<SelectListItem> DivisionOptions { get; set; } = [];
    }
}