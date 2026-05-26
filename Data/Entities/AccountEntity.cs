using PersonalAccount.Enums;

namespace PersonalAccount.Data.Entities;

public class AccountEntity
{
    public int Id { get; set; }
    public List<ConfirmationTokenEntity> ConfirmationTokens { get; set; } = [];
    public StudentProfileEntity? StudentProfile { get; set; }
    
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public AccountRoles Role { get; set; } 
}