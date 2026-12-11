using System.ComponentModel.DataAnnotations;

namespace ProjectDbStarter.ViewModels
{
    public class EditPlayerVm
    {
        public int PlayerId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string PlayerName { get; set; } = "";

        [Required]
        public int TeamId {get; set;}

        [Required]
        [StringLength(50)]
        public string City { get; set; } = "";

        [Required]
        public string Province { get; set; } = "";

        [Required]
        [EmailAddress(ErrorMessage = "You must insert a valid email.")]
        public string Email { get; set; } = "";

        [Required]
        [Phone]
        public string Phone { get; set; } = "";
    }
}