using ProjectDbStarter.Models;
using ProjectDbStarter.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Runtime.InteropServices;

namespace ProjectDbStarter.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class AdminController : Controller
    {
        public const int TeamsLimit = 50;
        private readonly BowlingDbContext _db;

        public AdminController(BowlingDbContext db)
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
                    Value = d.DivisionId.ToString(),
                    Text = d.DivisionName
                });
            }

            return options;
        }

        public SummaryVm GetTotalSummary(List<Team> teams)
        {
            SummaryVm summary = new SummaryVm();

            int totalTeams = teams.Count;           // total number of teams in the list
            int teamsWithFour = teams.Count(t => t.Players.Count == AppConstants.MaxNumberOfPlayers);
            int teamsWithoutFour = teams.Count(t => t.Players.Count < AppConstants.MaxNumberOfPlayers);

            int teamsPaid = teams.Count(t => t.RegistrationPaid == true);
            int teamsNotPaid = teams.Count(t => t.RegistrationPaid != true);

            int spacesRemaining = AppConstants.MaxTeamLimit - totalTeams;
            int totalPlayers = teams.Sum(t => t.Players.Count);
            int totalFees = AppConstants.RegistrationFee * teamsPaid;

            summary.TotalTeams = totalTeams;
            summary.TeamsWithFourPlayers = teamsWithFour;
            summary.TeamsWithLessThanFourPlayers = teamsWithoutFour;
            summary.PaidTeams = teamsPaid;
            summary.UnpaidTeams = teamsNotPaid;
            summary.SpacesRemaining = spacesRemaining;
            summary.TotalPlayers = totalPlayers;
            summary.RegistrationFees = totalFees;

            return summary;
        }

        public SummaryVm GetDivisionSummary(List<Team> teams)
        {
            SummaryVm summary = new SummaryVm();

            int totalTeams = teams.Count;           // total number of teams in the list
            int teamsWithFour = teams.Count(t => t.Players.Count == AppConstants.MaxNumberOfPlayers);
            int teamsWithoutFour = teams.Count(t => t.Players.Count < AppConstants.MaxNumberOfPlayers);

            int teamsPaid = teams.Count(t => t.RegistrationPaid == true);
            int teamsNotPaid = teams.Count(t => t.RegistrationPaid != true);

            int spacesRemaining = AppConstants.MaxTeamLimit - totalTeams;
            int totalPlayers = teams.Sum(t => t.Players.Count);
            int totalFees = AppConstants.RegistrationFee * teamsPaid;

            int divId = teams.First().DivisionId;
            string? divName = (from division in _db.Divisions
                               where division.DivisionId == divId
                               select division.DivisionName).FirstOrDefault();

            summary.TotalTeams = totalTeams;
            summary.TeamsWithFourPlayers = teamsWithFour;
            summary.TeamsWithLessThanFourPlayers = teamsWithoutFour;
            summary.PaidTeams = teamsPaid;
            summary.UnpaidTeams = teamsNotPaid;
            summary.SpacesRemaining = spacesRemaining;
            summary.TotalPlayers = totalPlayers;
            summary.RegistrationFees = totalFees;
            summary.DivisionId = divId;
            summary.DivisionName = divName;

            return summary;
        }

        public IActionResult Index(int? divisionId, bool? registrationPaid)
        {
            var teams = _db.Teams.ToList();

            int activeTeams = teams.Count();

            if (divisionId.HasValue)
            {
                teams = teams.Where(t => t.DivisionId == divisionId).ToList();
            }

            if (registrationPaid.HasValue)
            {
                teams = teams.Where(t => t.RegistrationPaid == registrationPaid).ToList();
            }

            var vm = new AdminIndexVm();
            vm.Teams = teams;
            vm.DivisionOptions = BuildDivisionOptions();
            vm.DivisionId = divisionId;
            vm.RegistrationPaid = registrationPaid;
            vm.remTeams = TeamsLimit - activeTeams;

            return View(vm);
        }

        [HttpGet]
        public IActionResult CreateTeam()
        {
            var vm = new EditTeamVm();
            var teams = _db.Teams.ToList();
            if (teams.Count() == AppConstants.MaxTeamLimit)
            {
                vm.isTeamsListFull = true;
            }
            else
            {
                vm.isTeamsListFull = false;
            }
            vm.DivisionOptions = BuildDivisionOptions();
            return View(vm);
        }

        [HttpPost]
        public IActionResult CreateTeam(EditTeamVm vm)
        {
            if (!ModelState.IsValid)
            {
                vm.DivisionOptions = BuildDivisionOptions();
                return View(vm);
            }
            var teams = _db.Teams.ToList();
            if (teams.Count() == AppConstants.MaxTeamLimit)
            {
                TempData["addErr"] = "Max of 50 teams. A previous team must be deleted prior to a new addition.";
                return RedirectToAction("Index");
            }
            Team team = new Team();

            team.TeamName = vm.TeamName;
            team.DivisionId = vm.DivisionId;

            _db.Teams.Add(team);
            _db.SaveChanges();

            //get db team, push id forward to edit to continue creation with re-used logic
            return RedirectToAction("EditTeam", new { id = team.TeamId });
        }

        [HttpGet]
        public IActionResult EditTeam(int id)
        {
            var team = _db.Teams.Include(t => t.Players).FirstOrDefault(m => m.TeamId == id);
            if (team == null)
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

        [HttpPost]
        public IActionResult EditTeam(EditTeamVm vm)
        {
            if (!ModelState.IsValid)
            {
                vm.DivisionOptions = BuildDivisionOptions();
                return View(vm);
            }

            var team = _db.Teams.Include(t => t.Players).FirstOrDefault(m => m.TeamId == vm.TeamId);
            if (team == null)
            {
                return NotFound();
            }

            team.TeamName = vm.TeamName;
            team.DivisionId = vm.DivisionId;
            team.RegistrationPaid = vm.RegistrationPaid;
            team.PaymentDate = vm.PaymentDate;

            _db.SaveChanges();
            return RedirectToAction("Index", "Admin");

        }

        public IActionResult DeleteTeam(int id)
        {
            var vm = new DeleteTeamVm();
            var team = _db.Teams.FirstOrDefault(t => t.TeamId == id);
            if (team == null)
            {
                return NotFound();
            }

            var divisionName = BuildDivisionOptions().FirstOrDefault(d => d.Value == team.DivisionId.ToString());
            if (divisionName == null)
            {
                return NotFound();
            }

            vm.DivisionName = divisionName;
            vm.Team = team;
            return View(vm);
        }

        public IActionResult DeleteTeamConfirmed(int id)
        {
            var players = _db.Players.Where(p => p.TeamId == id).ToList();
            if (players == null)
            {
                return NotFound();
            }

            var team = _db.Teams.FirstOrDefault(t => t.TeamId == id);
            if (team == null)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                _db.Players.RemoveRange(players);
                _db.Teams.Remove(team);
                _db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View();
        }

        [HttpGet]
        public IActionResult ManagePlayers(int id)
        {
            var team = _db.Teams.Include(t => t.Players).FirstOrDefault(m => m.TeamId == id);
            if (team == null)
            {
                return NotFound();
            }

            return View(team);
        }

        //not specified blatantly in use-cases but makes sense to implement
        [HttpGet]
        public IActionResult EditPlayer(int id)
        {
            var player = _db.Players.FirstOrDefault(p => p.PlayerId == id);
            if (player == null)
            {
                return NotFound();
            }

            var vm = new EditPlayerVm();
            vm.PlayerId = player.PlayerId;
            vm.TeamId = player.TeamId;
            vm.PlayerName = player.PlayerName;
            vm.City = player.City;
            vm.Province = player.Province;
            vm.Phone = player.Phone;
            vm.Email = player.Email;
            return View(vm);
        }

        [HttpPost]
        public IActionResult EditPlayer(EditPlayerVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var player = _db.Players.FirstOrDefault(p => p.PlayerId == vm.PlayerId);
            if (player == null)
            {
                return NotFound();
            }

            player.PlayerName = vm.PlayerName;
            player.City = vm.City;
            player.Province = vm.Province;
            player.Email = vm.Email;
            player.Phone = vm.Phone;

            _db.SaveChanges();

            return RedirectToAction("ManagePlayers", new { id = vm.TeamId });
        }

        [HttpGet]
        public IActionResult AddPlayer(int id)
        {
            var team = _db.Teams.Include(p => p.Players).FirstOrDefault(t => t.TeamId == id);
            if (team == null)
            {
                return NotFound();
            }
            if (team.Players.Count >= AppConstants.MaxNumberOfPlayers)
            {
                TempData["comms"] = "Teams max out at 4 players, an additional member cannot be added at this time.";
                return RedirectToAction("ManagePlayers", new { id = id });
            }
            var vm = new EditPlayerVm();
            vm.TeamId = team.TeamId;
            return View(vm);
        }

        [HttpPost]
        public IActionResult AddPlayer(EditPlayerVm vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            Player player = new Player();
            player.PlayerName = vm.PlayerName;
            player.City = vm.City;
            player.Province = vm.Province;
            player.Email = vm.Email;
            player.Phone = vm.Phone;
            player.TeamId = vm.TeamId;

            _db.Players.Add(player);
            _db.SaveChanges();
            return RedirectToAction("ManagePlayers", new { id = vm.TeamId });
        }


        public IActionResult RemovePlayer(int id)
        {
            var player = _db.Players.FirstOrDefault(p => p.PlayerId == id);
            if (player == null)
            {
                return NotFound();
            }
            return View(player);
        }

        [HttpPost]
        public IActionResult RemovePlayer(Player player)
        {
            if (ModelState.IsValid)
            {
                //delete
                int teamId = player.TeamId;
                _db.Players.Remove(player);
                _db.SaveChanges();

                //refund an invalid team
                var team = _db.Teams.Include(p => p.Players).FirstOrDefault(t => t.TeamId == player.TeamId);
                if (team == null)
                {
                    return NotFound();
                }
                if (team.Players.Count() < 4)
                {
                    team.RegistrationPaid = false;
                    team.PaymentDate = null;
                    _db.SaveChanges();
                    TempData["comms"] =
                        "This team has been temporarily refunded and may pay again once competition player requirements have been met.";
                }

                return RedirectToAction("ManagePlayers", new { id = teamId });
            }

            return View(player);
        }

        [HttpGet]
        public IActionResult MarkPaid(int id)
        {
            var team = _db.Teams.Include(p => p.Players).FirstOrDefault(t => t.TeamId == id);
            if (team == null)
            {
                return NotFound();
            }

            //must be at 4 players to be marked as paid
            if (team.Players.Count == 4)
            {
                team.RegistrationPaid = true;
                team.PaymentDate = DateTime.Today;
                _db.SaveChanges();
            }
            else
            {
                TempData["markPaidErr"] = "A team must have 4 players to pay their fee.";
            }

            return RedirectToAction("EditTeam", new { id = team.TeamId });
        }

        public IActionResult Summary()
        {
            // get a list of all teams with players included
            List<Team> teams = _db.Teams
                            .Include(p => p.Players)
                            .ToList();

            // if for whatever reason this is null, throw an error
            if (teams is null)
                return NotFound();

            SummaryVm vm = GetTotalSummary(teams);

            // send collection to view
            return View(vm);

        }

        public IActionResult DivisionSummary()
        {
            // get a list of lists, one for each division
            // be sure to get division name
            List<List<Team>> teamsByDivision = _db.Teams
                                                .Include(p => p.Players)
                                                .GroupBy(d => d.DivisionId)
                                                .Select(group => group.ToList())
                                                .ToList();

            if (teamsByDivision is null)
                return NotFound();

            List<SummaryVm> summaries = new();

            foreach (List<Team> division in teamsByDivision)
            {
                SummaryVm svm = GetDivisionSummary(division);
                summaries.Add(svm);
            }

            return View(summaries);

        }
    }
}