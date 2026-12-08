using System.ComponentModel.DataAnnotations;
using ProjectDbStarter.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Net.Http.Headers;

namespace ProjectDbStarter.ViewModels
{
    public class DeleteTeamVm
    {
        public Team team {get; set;}
        public SelectListItem divisionName {get; set;}
    }
}