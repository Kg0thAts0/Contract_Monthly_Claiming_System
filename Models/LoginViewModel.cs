using System.ComponentModel.DataAnnotations;

namespace Contract_Monthly_Claiming_System.Models
{
    public class LoginViewModel
    {

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }

    }
}
