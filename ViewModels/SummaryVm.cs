using System.ComponentModel.DataAnnotations;

namespace ProjectDbStarter.Models
{
    public class SummaryVm
    {
        public int TotalTeams;
        public int TeamsWithFourPlayers;
        public int TeamsWithLessThanFourPlayers;
        public int PaidTeams;
        public int UnpaidTeams;
        public int SpacesRemaining;
        public int TotalPlayers;
        public int RegistrationFees;
        public int DivisionId;
        public string DivisionName = "default";
    }
}