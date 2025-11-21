using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Task.Models {
    public class Test {
        [Key] 
        public int Id { get; set; }
        public int Age { get; set; }   
    }
}
