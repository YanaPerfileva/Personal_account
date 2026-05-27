using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalAccount.Enums;
using PersonalAccount.Services.Cabinet;
using PersonalAccount.ViewModels;

namespace PersonalAccount.Controllers
{
    [Authorize(Roles = AccountRoleConstants.Administrator)]
    public class AdminCabinetController(IAdminCabinetService cabinet) : Controller
    {
        [HttpGet]
        
        public async Task<IActionResult> Index()
        {
            var accounts = await cabinet.GetAllStudentAccounts();
            var profiles = await cabinet.GetAllStudentProfiles();

            var viewModels = profiles.Select(profiles => new AdminCabinetStudentViewModel
            {
                Email = accounts[profiles.Id].Email,
                FullName = profiles.FullName,
                GroupName = profiles.GroupName,
                PhotoUrl = profiles.PhotoUrl?.ToString(),
            });
            return View(new AdminCabinetViewModel
            {
                Students = profiles.Select(profiles => new AdminCabinetStudentViewModel
                {
                    Email = accounts[profiles.Id].Email,
                    FullName = profiles.FullName,
                    GroupName = profiles.GroupName,
                    PhotoUrl = profiles.PhotoUrl?.ToString(),
                }).ToList()

            });
        }

    }
}
