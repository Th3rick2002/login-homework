using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services.Interfaces;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers;

public class AuthController : Controller
{
    private readonly IAuthService _authService;
    
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    public IActionResult Login()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        if (!_authService.Login(model.Username, model.Password))
        {
            ModelState.AddModelError("", "Credenciales incorrectas");
            return View(model);
        }
        
        return RedirectToAction("Index", "Home");
    }
}