using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileSystemGlobbing;
using SmartLeaveManagement.DTOs;
using SmartLeaveManagement.Interfaces;
using SmartLeaveManagement.Models;

namespace SmartLeaveManagement.Services
{
    public class LeaveService : ILeaveService
    {
        private readonly ILeaveRepository _leaveRepository;

        public LeaveService(ILeaveRepository leaveRepository)
        {
            _leaveRepository = leaveRepository;
        }
        public async Task<List<LeaveRequest>> GetAllLeavesAsync()
        {
            return await _leaveRepository.GetAllAsync();
        }
        public async Task<List<LeaveRequest>> GetMyLeavesAsync(string employeeId)
        {
            return await _leaveRepository.GetByEmployeeIdAsync(employeeId);
        }
        public async Task<LeaveRequest> ApplyLeaveAsync(string employeeId, ApplyLeaveDto dto)
        {
            if(dto.FromDate > dto.ToDate)
                throw new ArgumentException("FromDate cannot be later than ToDate.");
            if(dto.FromDate < DateTime.Today)
                throw new ArgumentException("FromDate cannot be in the past.");
            var leaveRequest = new LeaveRequest
            {
                EmployeeId = employeeId,
                LeaveTypeId = dto.LeaveTypeId,
                FromDate = dto.FromDate,
                ToDate = dto.ToDate,
                Reason = dto.Reason,
                Status = LeaveStatus.Pending
            };
            return await _leaveRepository.AddAsync(leaveRequest);

        }
        public async Task<LeaveRequest> UpdateLeaveStatusAsync(int leaveId, string adminId, UpdateLeaveStatusDto dto)
        {
            // Check if leave exists
            var leave = await _leaveRepository.GetByIdAsync(leaveId)
                ?? throw new KeyNotFoundException($"Leave request #{leaveId} not found.");

            // Business Rule — Only pending leaves can be updated
            if (leave.Status != LeaveStatus.Pending)
                throw new InvalidOperationException("Only pending leaves can be updated.");

            leave.Status = Enum.Parse<LeaveStatus>(dto.Status);
            leave.AdminComment = dto.Comment;
            leave.ApprovedAt = DateTime.UtcNow;
            leave.ApprovedById = adminId;

            return await _leaveRepository.UpdateAsync(leave);
        }
    }
}
   
    