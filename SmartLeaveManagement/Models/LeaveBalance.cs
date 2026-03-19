namespace SmartLeaveManagement.Models
{
    public class LeaveBalance
    {
        public int Id { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public ApplicationUser Employee { get; set; } = null!;
        public int LeaveTypeId { get; set; }
        public LeaveType LeaveType { get; set; } = null!;
        public int TotalLeaves { get; set; }
        public int UsedLeaves { get; set; }
        public int RemainingLeaves => TotalLeaves - UsedLeaves;
        public int Year { get; set; } = DateTime.UtcNow.Year;
    }
}