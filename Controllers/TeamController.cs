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

        [Authorize(Policy = "AdminOnly")]
        public IActionResult Index()
        {
            // Order for predictable display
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

            return View(paidTeams);
        }

        public IActionResult Details(int id)
        {
            var team = _db.Teams.Include(t => t.Players).FirstOrDefault(m => m.TeamId == id);
            if (team == null)
            {
                return NotFound();
            }


            return View(team);
        }

        [HttpGet]
        public IActionResult Register()
        {

            return View(new TeamRegisterVm());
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
