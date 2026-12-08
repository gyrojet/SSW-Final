using System.ComponentModel.DataAnnotations;
using ProjectDbStarter.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProjectDbStarter.ViewModels
{
    public class AdminIndexVm
    {
        public int? DivisionId {get; set;}
        public bool? RegistrationPaid { get; set; }

        public List<Team> Teams {get; set;}
        public IEnumerable<SelectListItem> DivisionOptions { get; set; } = [];

        public int remTeams {get; set;}
    }
}