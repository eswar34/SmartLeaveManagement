using SmartLeaveManagement.DTOs;
using SmartLeaveManagement.Models;

namespace SmartLeaveManagement.Interfaces
{
    public interface ILeaveService
    {
        Task<List<LeaveRequest>> GetAllLeavesAsync();
        Task<List<LeaveRequest>> GetMyLeavesAsync(string employeeId);
        Task<LeaveRequest> ApplyLeaveAsync(string employeeId, ApplyLeaveDto dto);
        Task<LeaveRequest> UpdateLeaveStatusAsync(int leaveId, string adminId, UpdateLeaveStatusDto dto);
    }
}
