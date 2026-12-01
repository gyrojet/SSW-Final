using System.ComponentModel.DataAnnotations;

namespace ProjectDbStarter.Models
{
    public class PlayerRegisterVm
    {
        [Required]
        public string PlayerName { get; set; } = "";

        [Required]
        public string City { get; set; } = "";

        [Required]
        public string Province { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        [Phone]
        public string Phone { get; set; } = "";
    }
}