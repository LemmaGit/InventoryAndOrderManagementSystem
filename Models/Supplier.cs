using System.ComponentModel.DataAnnotations;

namespace InventoryAndOrderManagementSystem.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Name must be between 2 and 100 characters.")]
        [RegularExpression(@"^[A-Za-z][A-Za-z\s\.\-']*$",
            ErrorMessage = "Name can only contain letters, spaces, dots, hyphens and apostrophes.")]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = null!;
        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [RegularExpression(@"^(09|07)[0-9]{8}$",
            ErrorMessage = "Enter a valid phone#")]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; } = null!;
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = null!;
        //* Handle cases where a supplier has multiple phone#s
        public ICollection<Product> Products { get; set; } = [];
    }
}