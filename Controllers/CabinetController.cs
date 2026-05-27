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
public class CabinetController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var role = User.GetRole();
        if (role == null) return RedirectToAction("Error", "Home");

        return role.Value switch
        {
            AccountRoles.Administrator => RedirectToAction("Index", "AdminCabinet"),
            AccountRoles.Student => RedirectToAction("Index", "StudentCabinet"),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

}
