// campos del formulario de login
using System.ComponentModel.DataAnnotations;

namespace PruebaUpscale.Models.ViewModels;

public class LoginViewModel
{
    // DNI o CE
    [Required(ErrorMessage = "El tipo de documento es requerido")]
    public string DocumentType { get; set; } = "DNI";

    [Required(ErrorMessage = "El usuario es requerido")]
    [StringLength(20, MinimumLength = 6, ErrorMessage = "El numero de documento debe tener entre 6 y 20 caracteres")]
    public string DocumentNumber { get; set; } = string.Empty;

    // no se almacena, solo se usa para validar
    [Required(ErrorMessage = "La contrasena es requerida")]
    public string Password { get; set; } = string.Empty;
}
