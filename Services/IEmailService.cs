// contrato del servicio de correo
namespace PruebaUpscale.Services;

public interface IEmailService
{
    // notifica al usuario que su cuenta fue bloqueada
    Task SendAccountBlockedAsync(string to, string nombre);
}
