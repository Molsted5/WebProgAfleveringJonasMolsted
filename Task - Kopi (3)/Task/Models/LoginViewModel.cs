using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Task.Models {
    public class LoginViewModel {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "User Name is needed")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Password is needed")]
        public string Password { get; set; }
    }
}
