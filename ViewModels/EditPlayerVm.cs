using System.ComponentModel.DataAnnotations;

namespace ProjectDbStarter.ViewModels
{
    public class EditPlayerVm
    {
        [Required]
        [StringLength(50)]
        public string PlayerName { get; set; } = "";

        [Required]
        [StringLength(50)]
        public string City { get; set; } = "";

        [Required]
        public string Province { get; set; } = "";

        [Required]
        [EmailAddress(ErrorMessage = "You must insert a valid email.")]
        public string Email { get; set; } = "";

        [Required]
        [StringLength(10, MinimumLength = 10, ErrorMessage ="Phone Number must be a valid, 10 digit contact.")]
        [RegularExpression(@"^\d+$", ErrorMessage = "Phone Number Must be Numeric.")]
        public string Phone { get; set; } = "";
    }
}