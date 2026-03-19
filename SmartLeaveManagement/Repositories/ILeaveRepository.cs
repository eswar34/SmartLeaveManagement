using SmartLeaveManagement.Models;

namespace SmartLeaveManagement.Interfaces
{
    public interface ILeaveRepository
    {
        Task<List<LeaveRequest>> GetAllAsync();
        Task<List<LeaveRequest>> GetByEmployeeIdAsync(string employeeId);
        Task<LeaveRequest?> GetByIdAsync(int id);
        Task<LeaveRequest> AddAsync(LeaveRequest leaveRequest);
        Task<LeaveRequest> UpdateAsync(LeaveRequest leaveRequest);
    }
}
