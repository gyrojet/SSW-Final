using ProjectDbStarter.Models;
using ProjectDbStarter.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ProjectDbStarter.Controllers
{
[Authorize(Policy = "AdminOnly")]
public class AdminController : Controller
{
    private readonly BowlingDbContext _db;

    public AdminController(BowlingDbContext db)
    {
        _db = db;
    }

    public IEnumerable<SelectListItem> BuildDivisionOptions()
    {
        var options = new List<SelectListItem>();
        var divisions = _db.Divisions.ToList();

        foreach(var d in divisions)
        {
            options.Add(new SelectListItem
            {
                //this could end up being an issue parsing back and forth?
                Value = d.DivisionId.ToString(),
                Text = d.DivisionName
            });
        }

        return options;
    }

    [HttpGet]
    public IActionResult MarkPaid(int id)
    {
        var team = _db.Teams.FirstOrDefault(t => t.TeamId == id);
        if(team == null)
        {
            return NotFound();
        }

        //must be at 4 players to be marked as paid
        if(team.Players.Count == 4)
        {
            team.RegistrationPaid = true;
            team.PaymentDate = DateTime.Today;
            _db.SaveChanges();
        }

        TempData["markPaidErr"] = "A team must have 4 players to pay their fee.";
        
        return RedirectToAction("EditTeam", new {id = team.TeamId});
    }

    [HttpGet]
    public IActionResult EditTeam(int id)
    {
        var team = _db.Teams.Include(t => t.Players).FirstOrDefault(m => m.TeamId == id);
        if(team == null)
        {
            return NotFound();
        }

        var vm = new EditTeamVm();
        vm.TeamId = team.TeamId;
        vm.TeamName = team.TeamName;
        vm.DivisionId = team.DivisionId;
        vm.RegistrationPaid = team.RegistrationPaid;
        vm.PaymentDate = team.PaymentDate;
        vm.Players = team.Players; 
        vm.DivisionOptions = BuildDivisionOptions();     

        return View(vm); 
         
    }

    [HttpGet]
    public IActionResult ManagePlayers(int id)
    {
        var team = _db.Teams.Include(t => t.Players).FirstOrDefault(m => m.TeamId == id);
        if(team == null)
        {
            return NotFound();
        }

        return View(team);
    }
}
}