namespace TestApp.Domain.Entities;

// Sample entity backing JWT auth (only generated when UseJwt = true)
public class User : Common.BaseAuditableEntity
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
}
