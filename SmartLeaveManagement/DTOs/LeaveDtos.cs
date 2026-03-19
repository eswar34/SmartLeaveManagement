using System.ComponentModel.DataAnnotations;

namespace SmartLeaveManagement.DTOs
{
    public class LeaveResponseDto
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeEmail { get; set; } = string.Empty;
        public string LeaveType { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int TotalDays { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? AdminComment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    public class UpdateLeaveStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty; // Approved or Rejected

        public string? Comment { get; set; }
    }
    
     public class ApplyLeaveDto
    {
        [Required]
        public int LeaveTypeId { get; set; }

        [Required]
        public DateTime FromDate { get; set; }

        [Required]
        public DateTime ToDate { get; set; }

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;
    }
}

