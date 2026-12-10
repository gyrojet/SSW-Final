using ProjectDbStarter.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProjectDbStarter.ViewModels
{
    public class TeamPaidVm
    {
        public List<Team> Teams { get; set; } = [];
        public IEnumerable<SelectListItem> DivisionOptions { get; set; } = [];
    }
}