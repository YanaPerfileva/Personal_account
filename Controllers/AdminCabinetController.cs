using System.Security.Principal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalAccount.Enums;
using PersonalAccount.Repositories;
using PersonalAccount.Services.Cabinet;
using PersonalAccount.ViewModels;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace PersonalAccount.Controllers
{
   
    [Authorize(Roles = AccountRoleConstants.Administrator)]
    public class AdminCabinetController(
        IAdminCabinetService cabinet,
        IConfirmationTokenRepo tokenRepo) : Controller
    {
        private readonly IAdminCabinetService _cabinet = cabinet;
        private readonly IConfirmationTokenRepo _tokenRepo = tokenRepo;

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var accounts = await _cabinet.GetAllStudentAccounts();
            var profiles = await _cabinet.GetAllStudentProfiles();

            if (profiles == null || profiles.Count == 0)
            {
                return View(new AdminCabinetViewModel
                {
                    Students = new List<AdminCabinetStudentViewModel>()
                });
            }

            var studentViewModels = new List<AdminCabinetStudentViewModel>();

            foreach (var profile in profiles)
            {
              
                var isEmailConfirmed = await IsEmailConfirmedAsync(profile.AccountId);

                string email = string.Empty;
                if (accounts.ContainsKey(profile.AccountId))
                {
                    email = accounts[profile.AccountId].Email;
                }

                studentViewModels.Add(new AdminCabinetStudentViewModel
                {
                    AccountId = profile.AccountId,
                    Email = email,
                    FullName = profile.FullName,
                    GroupName = profile.GroupName,
                    PhotoUrl = profile.PhotoUrl?.ToString(),
                    IsEmailConfirmed = isEmailConfirmed
                });
            }

            return View(new AdminCabinetViewModel
            {
                Students = studentViewModels
            });
        }

       
        private async Task<bool> IsEmailConfirmedAsync(int accountId)
        {
            try
            {
               
                var tokens = await _tokenRepo.GetByAccountIdAsync(accountId);

               
                return tokens.Any(t => t.ConfirmedAt.HasValue);
            }
            catch
            {
                
                return false;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmStudentEmail(int accountId)
        {
            try
            {
                await _cabinet.ConfirmStudentEmailByAdminAsync(accountId);
                TempData["SuccessMessage"] = "Почта студента успешно подтверждена вручную администратором";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Ошибка при подтверждении: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }

}
   