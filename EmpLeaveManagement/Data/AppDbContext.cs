using EmpLeaveManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmpLeaveManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<Leave> Leaves { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "employee1", PasswordHash = "password1", FullName = "Rajnish Kumar", Role = Roles.Employee },
                new User { Id = 2, Username = "manager1", PasswordHash = "password2", FullName = "Priya Sharma", Role = Roles.Manager }
            );

            modelBuilder.Entity<LeaveType>().HasData(
                new LeaveType { Id = 1, Name = "Casual Leave" },
                new LeaveType { Id = 2, Name = "Sick Leave" },
                new LeaveType { Id = 3, Name = "Earned Leave" }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}
