// tabla de perfiles: datos personales y laborales del usuario
using System.ComponentModel.DataAnnotations;

namespace PruebaUpscale.Models.Entities;

public class UserProfile
{
    public int Id { get; set; }

    // enlaza este perfil con un usuario
    public int UserId { get; set; }

    // datos personales
    [Required]
    [MaxLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string PrimerApellido { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? SegundoApellido { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    [MaxLength(50)]
    public string? Nacionalidad { get; set; }

    [MaxLength(20)]
    public string? Sexo { get; set; }

    // correos
    [Required]
    [MaxLength(150)]
    public string CorreoPrincipal { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? CorreoSecundario { get; set; }

    // teléfonos
    [MaxLength(20)]
    public string? TelefonoMovil { get; set; }

    [MaxLength(20)]
    public string? TelefonoSecundario { get; set; }

    // datos laborales
    [MaxLength(50)]
    public string? TipoContratacion { get; set; }

    public DateOnly? FechaContratacion { get; set; }

    [MaxLength(100)]
    public string? Cargo { get; set; }

    [MaxLength(200)]
    public string? Entidad { get; set; }

    public User User { get; set; } = null!;
}
