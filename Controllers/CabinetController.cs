using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalAccount.Models;
using PersonalAccount.Models.Students;
using PersonalAccount.Repositories;
using PersonalAccount.Services;
using PersonalAccount.Utils;
using System.Security.Claims;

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


    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var studentId = User.GetId();
        if (studentId == null) return RedirectToAction("Error", "Home");

        var student = await _students.GetByIdAsync(studentId.Value);
        if (student == null) return Forbid();

        var model = new StudentEditViewModel
        {
            FullName = student.FullName,
            GroupName = student.GroupName,
            PhotoUrl = student.PhotoUrl?.ToString()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(StudentEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model); 
        }

        var studentId = User.GetId();
        if (studentId == null) return RedirectToAction("Error", "Home");

        var student = new StudentModel
        {
            Id = studentId.Value,
            FullName = model.FullName,
            GroupName = model.GroupName,
            Email = User.FindFirst(ClaimTypes.Email)?.Value ?? throw new InvalidOperationException("Email не найден"),
            PhotoUrl = model.PhotoUrl?.ToUri() 
        };

        await _students.UpdateByIdAsync(studentId.Value, student);

        return RedirectToAction("Index");
    }
}