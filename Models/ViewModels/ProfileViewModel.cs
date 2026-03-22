// datos que se muestran en la pantalla de perfil
namespace PruebaUpscale.Models.ViewModels;

public class ProfileViewModel
{
    public string DocumentType { get; set; } = string.Empty;
    public string DocumentNumber { get; set; } = string.Empty;

    // datos personales
    public string Nombres { get; set; } = string.Empty;
    public string PrimerApellido { get; set; } = string.Empty;
    public string? SegundoApellido { get; set; }
    public string NombreCompleto =>
        string.IsNullOrWhiteSpace(SegundoApellido)
            ? $"{PrimerApellido}, {Nombres}"
            : $"{PrimerApellido} {SegundoApellido}, {Nombres}";
    public DateOnly? FechaNacimiento { get; set; }
    public string? Nacionalidad { get; set; }
    public string? Sexo { get; set; }

    // contacto
    public string CorreoPrincipal { get; set; } = string.Empty;
    public string? CorreoSecundario { get; set; }
    public string? TelefonoMovil { get; set; }
    public string? TelefonoSecundario { get; set; }

    // datos laborales
    public string? TipoContratacion { get; set; }
    public DateOnly? FechaContratacion { get; set; }
    public string? Cargo { get; set; }
    public string? Entidad { get; set; }
}
