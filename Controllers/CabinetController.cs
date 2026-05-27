using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalAccount.Enums;
using PersonalAccount.Models;
using PersonalAccount.Services;
using PersonalAccount.Services.Cabinet;
using PersonalAccount.Services.Confirmation;
using PersonalAccount.Utils;
using PersonalAccount.ViewModels;
namespace PersonalAccount.Controllers;

[Authorize]
public class CabinetController(IStudentCabinetService studentCabinet, IAdminCabinetService adminCabinet, IConfirmationTokenService confirmation) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var role = User.GetRole();
        if (role == null) return RedirectToAction("Error", "Home");

        return role.Value switch
        {
            AccountRoles.Administrator => RedirectToAction("Administrator"),
            AccountRoles.Student => RedirectToAction("Student"),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    [HttpGet]
    [Authorize(Roles = AccountRoleConstants.Administrator)]

    public async Task<IActionResult> Administrator()
    {
        var accounts = await adminCabinet.GetAllStudentAccounts();
        var profiles = await adminCabinet.GetAllStudentProfiles();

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

    [HttpGet]
    [Authorize(Roles = AccountRoleConstants.Student)]

    public async Task<IActionResult> Student()
    {
        var accountId = User.GetId();
        var accountEmail = User.GetEmail();
        if (accountId == null || accountEmail == null) return RedirectToAction("Error", "Home");
    var student = await studentCabinet.GetByAccountIdAsync(accountId.Value);
        if (student == null ) return RedirectToAction("Error", "Home");

    var isEmailConfirmed = await confirmation.HasAnyConfirmedTokenAsync(student.Id);
        
        return View(new StudentCabinetViewModel
        {
            Email =  accountEmail,
            FullName = student.FullName,
            GroupName =  student.GroupName,
            PhotoUrl = student.PhotoUrl?.ToString(),
            IsEmailConfirmed = isEmailConfirmed
});
    }
}
