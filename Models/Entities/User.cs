// tabla de usuarios: credenciales y estado de la cuenta
using System.ComponentModel.DataAnnotations;

namespace PruebaUpscale.Models.Entities;

public class User
{
    public int Id { get; set; }

    // DNI o CE
    [Required]
    [MaxLength(3)]
    public string DocumentType { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string DocumentNumber { get; set; } = string.Empty;

    // hash bcrypt, nunca texto plano
    [Required]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public bool IsBlocked { get; set; } = false;

    // hasta cuando dura el bloqueo
    public DateTime? BlockedUntil { get; set; }

    // se resetea al loguearse bien
    public int FailedAttempts { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? LastLoginAt { get; set; }

    public UserProfile? Profile { get; set; }
}
