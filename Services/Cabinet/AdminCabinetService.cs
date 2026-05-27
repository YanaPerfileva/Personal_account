using PersonalAccount.Models;
using PersonalAccount.Repositories;

namespace PersonalAccount.Services.Cabinet
{
    public class AdminCabinetService(IAccountRepo accounts, IStudentProfileRepo studentProfiles) : IAdminCabinetService

    {
       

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
