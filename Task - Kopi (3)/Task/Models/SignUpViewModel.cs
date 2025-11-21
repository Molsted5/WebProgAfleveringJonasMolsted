using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Task.Models {
    public class SignUpViewModel {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "User Name is needed")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "User Name must be atleast 2 long")]
        [RegularExpression(@"^.*[A-Z].*", ErrorMessage = "User Name must have a capitalized letter")]
        public string UserName { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Password is needed")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Password must be atleast 2 long")]
        [RegularExpression(@"^.*[1-9].*", ErrorMessage = "Password must have a number")]
        public string Password { get; set; }
    }
}
