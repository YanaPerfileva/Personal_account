using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalAccount.Models.Students;
using PersonalAccount.Repositories;
using PersonalAccount.Services;
using PersonalAccount.Utils;

namespace PersonalAccount.Controllers;

[Authorize]
public class CabinetController : Controller
{
    private readonly IStudentService _students;

    public CabinetController(IStudentService students)
    {
        _students = students;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var studentId = User.GetId();
        if (studentId == null) return RedirectToAction("Error", "Home");

        var student = await _students.GetByIdAsync(studentId.Value);
        if (student == null) return Forbid();

        return View(student);
    }
}