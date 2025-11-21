using Microsoft.EntityFrameworkCore;
using Task.Models;

namespace Task.Data {
    public class ApplicationDbContext : DbContext {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {
            
        }

        public DbSet<UserAccount> UserAccounts { get; set; }

        public DbSet<Pictures> Pictures { get; set; }

        /*protected override void OnModelCreating( ModelBuilder modelBuilder ) {
            modelBuilder.Entity<WebUser>().HasData(
                new WebUser { Id = 1, Name = "User1" },
                new WebUser { Id = 2, Name = "User2" }
                );
        }*/

        public DbSet<Test> Tests { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Category> Category { get; set; }

        public DbSet<Task.Models.LoginViewModel> LoginViewModel { get; set; } = default!;
        public DbSet<Task.Models.SignUpViewModel> SignUpViewModel { get; set; } = default!;

    }
}
