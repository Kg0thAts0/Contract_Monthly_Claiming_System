using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Contract_Monthly_Claiming_System.Models
{
    public class LecturerModel
    {

        [Key]
        public int UserId { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; }

        [Required, StringLength(100)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; } // Store hashed password, not plain text

        [StringLength(20)]
        public string Role { get; set; } // "Lecturer", "Coordinator", "Admin"

        // Navigation property
        public ICollection<Claim> Claims { get; set; }

    }
}
