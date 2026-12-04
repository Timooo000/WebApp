using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models
{
    public class UserInputModel
    {
        [Required(ErrorMessage = "First name is required.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course is required.")]
        [StringLength(100, ErrorMessage = "Course must be 100 characters or fewer.")]
        public string Course { get; set; } = string.Empty;
    }
}