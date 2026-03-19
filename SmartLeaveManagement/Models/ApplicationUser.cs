using Microsoft.AspNetCore.Identity;

namespace SmartLeaveManagement.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }= string.Empty;
        public string Department { get; set; }= string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }= DateTime.Now;
    }
}
