using ProjectDbStarter.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjectDbStarter.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ProjectDbStarter.Controllers
{
    public class TeamController : Controller
    {
        private readonly BowlingDbContext _db;

        public TeamController(BowlingDbContext db)
        {
            _db = db;
        }

        public IEnumerable<SelectListItem> BuildDivisionOptions()
        {
            var options = new List<SelectListItem>();
            var divisions = _db.Divisions.ToList();

            foreach (var d in divisions)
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

        [Authorize(Policy = "AdminOnly")]
        public IActionResult Index()
        {
            var teams = _db.Teams.ToList();

            return View(teams);
        }

        public IActionResult Paid()
        {
            List<Team> teams = _db.Teams.ToList();
            List<Team> paidTeams = [];

            foreach (var team in teams)
            {
                if (team.RegistrationPaid == true)
                {
                    paidTeams.Add(team);
                }
            }

            TeamPaidVm vm = new TeamPaidVm();
            vm.Teams = paidTeams;
            vm.DivisionOptions = BuildDivisionOptions();

            return View(vm);
        }

        public IActionResult Details(int id)
        {
            var team = _db.Teams.Include(t => t.Players)
                .FirstOrDefault(m => m.TeamId == id);

            if (team == null)
            {
                return NotFound();
            }

            TeamDetailsVm vm = new TeamDetailsVm();
            vm.Team = team;
            vm.DivisionOptions = BuildDivisionOptions();

            return View(vm);
        }

        [HttpGet]
        public IActionResult Register()
        {
            var vm = new TeamRegisterVm();
            var teams = _db.Teams.ToList();
            vm.DivisionOptions = BuildDivisionOptions();
            int teamsCount = teams.Count();
            if (teamsCount == AppConstants.MaxTeamLimit)
            {
                vm.isTeamsListFull = true;
            }
            return View(vm);
        }

        [HttpPost]
        public IActionResult Register(TeamRegisterVm vm)
        {
            if (_db.Teams.Any(t => t.TeamName == vm.TeamName))
            {
                ModelState.AddModelError("TeamName", "Team name already exists.");
            }

            if (!ModelState.IsValid)
            {
                vm.DivisionOptions = BuildDivisionOptions();
                return View(vm);
            }

            Team team = new Team
            {
                TeamName = vm.TeamName,
                DivisionId = vm.DivisionId,
                RegistrationPaid = false,
                PaymentDate = null
            };

            PlayerRegisterVm[] players =
            {
                vm.Player1,
                vm.Player2,
                vm.Player3,
                vm.Player4
            };

            foreach (var player in players)
            {
                team.Players.Add(new Player
                {
                    PlayerName = player.PlayerName,
                    City = player.City,
                    Province = player.Province,
                    Email = player.Email,
                    Phone = player.Phone
                });
            }

            _db.Teams.Add(team);
            _db.SaveChanges();

            return RedirectToAction("Details", new { id = team.TeamId });
        }
    }
}