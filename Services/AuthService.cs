// logica de login y bloqueo de cuenta
using Microsoft.EntityFrameworkCore;
using PruebaUpscale.Data;
using PruebaUpscale.Models.Entities;

namespace PruebaUpscale.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IEmailService _email;

    // maximo de intentos antes de bloquear
    public const int MaxFailedAttempts = 5;

    // duracion del bloqueo
    public const int BlockDurationMinutes = 15;

    public AuthService(AppDbContext db, IEmailService email)
    {
        _db = db;
        _email = email;
    }

    // valida credenciales y aplica el control de intentos fallidos
    public async Task<(LoginResult Result, User? User)> ValidateLoginAsync(
        string documentType, string documentNumber, string password)
    {
        // busca el usuario por documento
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.DocumentType == documentType && u.DocumentNumber == documentNumber);

        if (user is null)
            return (LoginResult.UserNotFound, null);

        if (!user.IsActive)
            return (LoginResult.AccountInactive, null);

        // verifica si esta bloqueada
        if (user.IsBlocked)
        {
            // si ya paso el tiempo de bloqueo, desbloquea automaticamente
            if (user.BlockedUntil.HasValue && user.BlockedUntil > DateTime.UtcNow)
                return (LoginResult.AccountBlocked, null);

            user.IsBlocked = false;
            user.FailedAttempts = 0;
            user.BlockedUntil = null;
            await _db.SaveChangesAsync();
        }

        // verifica la contrasena con bcrypt
        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            user.FailedAttempts++;

            // si llego al maximo, bloquea y notifica por correo
            if (user.FailedAttempts >= MaxFailedAttempts)
            {
                user.IsBlocked = true;
                user.BlockedUntil = DateTime.UtcNow.AddMinutes(BlockDurationMinutes);
                await _db.SaveChangesAsync();

                var profile = await _db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
                if (profile?.CorreoPrincipal is not null)
                    _ = _email.SendAccountBlockedAsync(profile.CorreoPrincipal, profile.Nombres);

                return (LoginResult.AccountBlocked, null);
            }

            await _db.SaveChangesAsync();
            return (LoginResult.InvalidPassword, null);
        }

        // login exitoso: resetea intentos y registra el ultimo acceso
        user.FailedAttempts = 0;
        user.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return (LoginResult.Success, user);
    }

    // devuelve el perfil del usuario por su id
    public async Task<UserProfile?> GetUserProfileAsync(int userId)
    {
        return await _db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
    }

}
