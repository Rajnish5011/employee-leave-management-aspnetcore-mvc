using System.ComponentModel.DataAnnotations;

namespace EmpLeaveManagement.Models
{
    public class LeaveType
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
    }
}
