// login, logout y pantalla de cuenta bloqueada
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using PruebaUpscale.Models.ViewModels;
using PruebaUpscale.Services;
using System.Security.Claims;

namespace PruebaUpscale.Controllers;

public class AccountController : Controller
{
    private readonly IAuthService _authService;

    public AccountController(IAuthService authService)
    {
        _authService = authService;
    }

    // formulario de login
    [HttpGet]
    public IActionResult Login(string? expired)
    {
        // si ya tiene sesion activa va directo al perfil
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Profile", "Home");

        ViewBag.SessionExpired = expired == "true";

        return View(new LoginViewModel());
    }

    // procesa el formulario de login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var (result, user) = await _authService.ValidateLoginAsync(
            model.DocumentType, model.DocumentNumber, model.Password);

        switch (result)
        {
            case LoginResult.Success:
                // carga el nombre del usuario para guardarlo en la cookie
                var profile = await _authService.GetUserProfileAsync(user!.Id);
                var nombreCompleto = profile is not null
                    ? $"{profile.PrimerApellido} {profile.SegundoApellido}, {profile.Nombres}".Trim().TrimStart(',').Trim()
                    : user.DocumentNumber;

                // crea la cookie de sesion con los datos del usuario
                var claims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, user!.Id.ToString()),
                    new(ClaimTypes.Name, $"{user.DocumentType}:{user.DocumentNumber}"),
                    new(ClaimTypes.GivenName, nombreCompleto)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return RedirectToAction("Profile", "Home");

            case LoginResult.AccountBlocked:
                return RedirectToAction("Blocked");

            case LoginResult.UserNotFound:
            case LoginResult.InvalidPassword:
            case LoginResult.AccountInactive:
                // mensaje generico para no revelar si el usuario existe
                ModelState.AddModelError("DocumentNumber", "Credenciales incorrectas");
                break;
        }

        return View(model);
    }

    // pantalla de cuenta bloqueada
    [HttpGet]
    public IActionResult Blocked()
    {
        ViewBag.MaxAttempts = AuthService.MaxFailedAttempts;
        ViewBag.BlockMinutes = AuthService.BlockDurationMinutes;
        return View();
    }

    // cierra la sesion
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    // renueva la cookie desde el modal de timeout que se llama por ajax
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ExtendSession()
    {
        // renueva la cookie automaticamente al recibir el request
        return Ok();
    }
}
