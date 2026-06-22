using Microsoft.AspNetCore.Identity;

namespace Virtual_Account_Issuing_system.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = String.Empty;
        public string PasswordHash { get; set; } = String.Empty;
        public Role Role { get; set; }
        public long? RoleId { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public bool IsEnabled { get; set; }
    }
}
