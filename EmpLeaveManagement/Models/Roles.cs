using System.ComponentModel.DataAnnotations;

namespace EmpLeaveManagement.Models
{
    public static class Roles
    {
        public const string Employee = "Employee";
        public const string Manager = "Manager";
    }

    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; } 

        [Required, MaxLength(200)]
        public string FullName { get; set; }

        [Required, MaxLength(50)]
        public string Role { get; set; }
    }
}
