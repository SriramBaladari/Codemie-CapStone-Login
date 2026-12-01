using LoginApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace LoginApp.Controllers;

public class LoginController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        ViewBag.SuccessMessage = $"Welcome, {model.Email}! This is a local demo message; no authentication was performed.";
        ModelState.Clear();
        return View();
    }
}
