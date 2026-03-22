// contrato del servicio de autenticacion
using PruebaUpscale.Models.Entities;

namespace PruebaUpscale.Services;

// posibles resultados de un intento de login
public enum LoginResult
{
    Success,
    UserNotFound,
    InvalidPassword,
    AccountBlocked,
    AccountInactive
}

public interface IAuthService
{
    // valida credenciales y retorna el resultado
    Task<(LoginResult Result, User? User)> ValidateLoginAsync(string documentType, string documentNumber, string password);

    // obtiene el perfil del usuario por su id
    Task<UserProfile?> GetUserProfileAsync(int userId);
}
