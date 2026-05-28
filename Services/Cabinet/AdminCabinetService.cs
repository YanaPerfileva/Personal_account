using Microsoft.EntityFrameworkCore;
using PersonalAccount.Models;
using PersonalAccount.Repositories;

namespace PersonalAccount.Services.Cabinet
{
    public class AdminCabinetService(IAccountRepo accounts, IStudentProfileRepo studentProfiles, IConfirmationTokenRepo tokenRepo) : IAdminCabinetService
    {
        public async Task ConfirmStudentEmailByAdminAsync(int accountId)
        {
            try
            {
                
                var tokens = await tokenRepo.GetByAccountIdAsync(accountId);

                
                var unconfirmedToken = tokens.FirstOrDefault(t => !t.ConfirmedAt.HasValue);

                if (unconfirmedToken != null)
                {
                   
                    await tokenRepo.ConfirmByIdAsync(unconfirmedToken.Id);
                }
                else
                {
                    
                    var newToken = new ConfirmationTokenModel
                    {
                        AccountId = accountId,
                        ExpiresAt = DateTime.UtcNow.AddHours(24),
                        ConfirmedAt = DateTime.UtcNow 
                    };

                    await tokenRepo.CreateAsync(newToken);
                }

            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при подтверждении почты: {ex.Message}", ex);
            }
        }

        public async Task<Dictionary<int, AccountModel>> GetAllStudentAccounts()
        {
            var studentAccounts = await accounts.GetAllByRoleAsync(Enums.AccountRoles.Student);
            return studentAccounts.ToDictionary(account => account.Id);
        }

        public async Task<List<StudentProfileModel>> GetAllStudentProfiles()
        {
            return await studentProfiles.GetAllAsync();
        }
    }
}
