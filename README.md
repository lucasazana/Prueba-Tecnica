# Prueba Tecnica — Programador Web

Sistema de gestion de usuarios con login, control de intentos fallidos y perfil de usuario.

## Stack utilizado

- **Framework:** ASP.NET Core MVC (.NET 10 LTS)
- **Frontend:** Razor + Bootstrap 5.3 + Bootstrap Icons (CDN)
- **Base de datos:** SQL Server 2022
- **ORM:** Entity Framework Core 10 (Code-First)
- **Seguridad:** BCrypt, Cookie Authentication, AntiForgeryToken

## Requisitos previos

### 1. .NET 10 SDK
Descarga: https://dotnet.microsoft.com/download

### 2. SQL Server

**Opcion A — Docker (recomendado, funciona en Windows/Mac/Linux):**
```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=tu.contraseña" \
  -p 1433:1433 --name sqlserver \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

Luego actualiza el connection string en `appsettings.json`:
```json
"DefaultConnection": "Server=localhost,1433;Database=prueba_tecnica_db;User Id=sa;Password=tu.contraseña;TrustServerCertificate=true"
```

**Opcion B — Windows con LocalDB (viene con Visual Studio):**
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=prueba_tecnica_db;Trusted_Connection=true"
```

## Como ejecutar

```bash
# 1. Clonar el repositorio
git clone <url-del-repo>
cd <nombre-del-repo>

# 2. Crear el archivo de configuracion local
cp appsettings.example.json appsettings.json
```

Editar `appsettings.json` con los valores reales:
- `ConnectionStrings.DefaultConnection` → cadena de conexion a SQL Server
- `Smtp.User` / `Smtp.Password` → correo Gmail y su App Password (para notificaciones de bloqueo)

```bash
# 3. Aplicar migraciones (crea la base de datos y el usuario de prueba)
dotnet ef database update

# 4. Ejecutar la aplicacion
dotnet run
```

Abrir en el navegador: `http://localhost:5234`

## Credenciales de prueba

| Campo | Valor |
|-------|-------|
| Tipo de documento | DNI |
| Numero de documento | 07079879 |
| Contraseña | july.prueba |

> **Para probar el correo de bloqueo:** el usuario de prueba tiene un correo fijo en el seed.
> Para recibir la notificacion en tu propio correo, actualiza el campo `CorreoPrincipal`
> directamente en la base de datos con tu direccion, o modifica el seed en `Data/AppDbContext.cs`
> antes de correr las migraciones.

## Funcionalidades implementadas

- Login con validacion de credenciales (DNI / CE)
- Hash de contraseñas con BCrypt
- Control de intentos fallidos: bloqueo temporal tras 5 intentos (15 minutos)
- Auto-desbloqueo al volver a intentar login despues del tiempo de bloqueo
- Perfil de usuario con informacion personal y laboral
- Timeout de sesion: modal de advertencia a los 20 minutos de inactividad
- Extension de sesion desde el modal sin recargar la pagina
- Redireccion al login con toast informativo cuando la sesion expira

## Estructura del proyecto

```
/
├── Controllers/
│   ├── AccountController.cs      → login, logout, bloqueo, extension de sesion
│   └── HomeController.cs         → perfil (requiere autenticacion)
├── Models/
│   ├── Entities/                  → User, UserProfile (tablas de la BD)
│   └── ViewModels/                → LoginViewModel, ProfileViewModel
├── Data/
│   └── AppDbContext.cs            → contexto EF Core, relaciones y seed
├── Migrations/
│   └── *                         → migracion unica "Init" generada por EF Core
├── Services/
│   ├── IAuthService.cs            → interfaz de autenticacion
│   ├── AuthService.cs             → logica de login, bloqueo y desbloqueo
│   ├── IEmailService.cs           → interfaz de correo
│   └── EmailService.cs            → envio de correos via SMTP
├── Views/
│   ├── Account/                   → Login.cshtml, Blocked.cshtml
│   ├── Home/                      → Profile.cshtml
│   ├── Emails/                    → AccountBlocked.html (template de correo)
│   └── Shared/                    → _Layout, _LayoutLogin, _Footer, _SessionTimeout
├── wwwroot/
│   ├── css/site.css               → estilos propios del proyecto
│   ├── js/session-timer.js        → timer de inactividad y modal de timeout
│   └── images/                    → assets locales
├── Program.cs                     → registro de servicios y pipeline de la app
└── appsettings.example.json       → plantilla de configuracion (editar con credenciales propias)
```
