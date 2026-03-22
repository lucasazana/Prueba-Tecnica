// pantallas protegidas: solo accesibles con sesion activa
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaUpscale.Models.ViewModels;
using PruebaUpscale.Services;
using System.Security.Claims;

namespace PruebaUpscale.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IAuthService _authService;

    public HomeController(IAuthService authService)
    {
        _authService = authService;
    }

    // pantalla de perfil del usuario autenticado
    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        // lee el id del usuario desde la cookie de sesion
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim is null) return RedirectToAction("Login", "Account");

        var userId = int.Parse(userIdClaim);

        // lee tipo y numero de documento desde la cookie
        var nameClaim = User.FindFirst(ClaimTypes.Name)?.Value ?? "";
        var parts = nameClaim.Split(':');

        // carga el perfil desde la base de datos
        var profile = await _authService.GetUserProfileAsync(userId);
        if (profile is null) return RedirectToAction("Login", "Account");

        var model = new ProfileViewModel
        {
            DocumentType = parts.Length > 0 ? parts[0] : "",
            DocumentNumber = parts.Length > 1 ? parts[1] : "",
            Nombres = profile.Nombres,
            PrimerApellido = profile.PrimerApellido,
            SegundoApellido = profile.SegundoApellido,
            FechaNacimiento = profile.FechaNacimiento,
            Nacionalidad = profile.Nacionalidad,
            Sexo = profile.Sexo,
            CorreoPrincipal = profile.CorreoPrincipal,
            CorreoSecundario = profile.CorreoSecundario,
            TelefonoMovil = profile.TelefonoMovil,
            TelefonoSecundario = profile.TelefonoSecundario,
            TipoContratacion = profile.TipoContratacion,
            FechaContratacion = profile.FechaContratacion,
            Cargo = profile.Cargo,
            Entidad = profile.Entidad
        };

        return View(model);
    }
}
