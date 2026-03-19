using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLeaveManagement.DTOs;
using SmartLeaveManagement.Interfaces;
using SmartLeaveManagement.Models;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LeaveController : ControllerBase
{
    private readonly ILeaveService _leaveService;

    public LeaveController(ILeaveService leaveService)
    {
        _leaveService = leaveService;
    }

    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // ↓ ADD MapToDto METHOD HERE ↓
    private LeaveResponseDto MapToDto(LeaveRequest leave) => new()
    {
        Id = leave.Id,
        EmployeeName = leave.Employee?.FullName ?? "",
        EmployeeEmail = leave.Employee?.Email ?? "",
        LeaveType = leave.LeaveType?.Name ?? "",
        FromDate = leave.FromDate,
        ToDate = leave.ToDate,
        TotalDays = leave.TotalDays,
        Reason = leave.Reason,
        Status = leave.Status.ToString(),
        AdminComment = leave.AdminComment,
        CreatedAt = leave.CreatedAt
    };

    // GET my-leaves
    [HttpGet("my-leaves")]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> GetMyLeaves()
    {
        var employeeId = GetUserId();
        var leaves = await _leaveService.GetMyLeavesAsync(employeeId);
        return Ok(leaves.Select(l => MapToDto(l))); // ← UPDATED
    }

    // POST apply
    [HttpPost("apply")]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> ApplyLeave([FromBody] ApplyLeaveDto dto)
    {
        var employeeId = GetUserId();
        var result = await _leaveService.ApplyLeaveAsync(employeeId, dto);
        return Ok(MapToDto(result)); // ← UPDATED
    }

    // GET all
    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllLeaves()
    {
        var leaves = await _leaveService.GetAllLeavesAsync();
        return Ok(leaves.Select(l => MapToDto(l))); // ← UPDATED
    }

    // PUT status
    [HttpPut("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(
        int id, [FromBody] UpdateLeaveStatusDto dto)
    {
        var adminId = GetUserId();
        var result = await _leaveService
            .UpdateLeaveStatusAsync(id, adminId, dto);
        return Ok(MapToDto(result)); // ← UPDATED
    }
}