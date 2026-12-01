using System.ComponentModel.DataAnnotations;

namespace ProjectDbStarter.Models
{
    public class Team
    {
        public int TeamId { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string TeamName { get; set; } = "";
        [Range(1, 5)]
        public int DivisionId { get; set; }
        public bool RegistrationPaid { get; set; }
        public DateTime? PaymentDate { get; set; }

        public List<Player> Players { get; set; } = new List<Player>();

        public Team() { }
    }
}


