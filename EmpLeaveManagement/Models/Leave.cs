using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmpLeaveManagement.Models
{
    public class Leave
    {
        public int Id { get; set; }

        [Required, ForeignKey("User")]
        public int EmployeeId { get; set; }
        public User Employee { get; set; }

        [Required]
        public int LeaveTypeId { get; set; }
        public LeaveType LeaveType { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        public int TotalDays { get; set; }

        public string Comments { get; set; }

        [Required]
        public string Status { get; set; } 

        public string ManagerComments { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}
