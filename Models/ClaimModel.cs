using System.ComponentModel.DataAnnotations;

namespace Contract_Monthly_Claiming_System.Models
{
    public class ClaimModel
    {

        [Key]
        public int ClaimId { get; set; }

        [Required]
        public int UserId { get; set; }  // Foreign key to User

        [Required]
        public DateTime ClaimMonth { get; set; } // Month & Year

        [Required]
        public int HoursWorked { get; set; }

        [Required]
        public decimal HourlyRate { get; set; }

        [Required]
        public decimal TotalAmount { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // "Pending", "Approved", "Rejected"

        public string RejectionReason { get; set; }

        // Navigation properties
        public User User { get; set; }
        public ICollection<SupportingDocument> SupportingDocuments { get; set; }

    }
}
