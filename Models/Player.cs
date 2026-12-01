using System.ComponentModel.DataAnnotations;

namespace ProjectDbStarter.Models
{
    public class Player
    {
        public int PlayerId { get; set; }
        public int TeamId { get; set; }

        [Required]
        public string PlayerName { get; set; } = "";

        [Required]
        public string City { get; set; } = "";

        [Required]
        public string Province { get; set; } = "";

        [Required]
        public string Email { get; set; } = "";

        [Required]
        public string Phone { get; set; } = "";

        public Player() { }
    }
}