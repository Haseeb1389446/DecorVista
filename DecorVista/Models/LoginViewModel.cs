using System.ComponentModel.DataAnnotations;

namespace DecorVista.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "User name is required")]
        [StringLength(100, ErrorMessage = "User name cannot be longer than 100 characters")]
        public string user_name { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long")]
        public string user_password { get; set; }
    }
}
