using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Contract_Monthly_Claiming_System.Models
{
    public class SupportingDocumentModel
    {

        [Key]
        public int DocumentId { get; set; }

        [Required]
        public int ClaimId { get; set; }  // Foreign key to Claim

        [Required]
        public string FileName { get; set; }

        [Required]
        public string FilePath { get; set; }  // Path where file is stored

        public DateTime UploadedAt { get; set; } = DateTime.Now;

        // Navigation property
        public Claim Claim { get; set; }
    }
}
