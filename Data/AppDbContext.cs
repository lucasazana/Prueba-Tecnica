// conexion a la base de datos: tablas, relaciones y datos iniciales
using Microsoft.EntityFrameworkCore;
using PruebaUpscale.Models.Entities;

namespace PruebaUpscale.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }

    public DbSet<UserProfile> UserProfiles { get; set; }

    // relaciones y datos iniciales
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // no puede haber dos usuarios con el mismo documento
        modelBuilder.Entity<User>()
            .HasIndex(u => new { u.DocumentType, u.DocumentNumber })
            .IsUnique();

        // cada usuario tiene un solo perfil, si se borra el usuario se borra el perfil
        modelBuilder.Entity<UserProfile>()
            .HasOne(p => p.User)
            .WithOne(u => u.Profile)
            .HasForeignKey<UserProfile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserProfile>()
            .HasIndex(p => p.UserId)
            .IsUnique();

        // usuario de prueba
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = 1,
            DocumentType = "DNI",
            DocumentNumber = "07079879",
            // contraseña hasheada - "july.prueba"
            PasswordHash = "$2a$12$ClkUWPefArbCBSdAr4ajJucnhwUJw.oHbOyKe35Lqyrpz90I5WpUy",
            IsActive = true,
            IsBlocked = false,
            FailedAttempts = 0,
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });

        // perfil del usuario de prueba
        modelBuilder.Entity<UserProfile>().HasData(new UserProfile
        {
            Id = 1,
            UserId = 1,
            Nombres = "July Camila",
            PrimerApellido = "Mendoza",
            SegundoApellido = "Quispe",
            FechaNacimiento = new DateOnly(1944, 4, 1),
            Nacionalidad = "Peruana",
            Sexo = "Femenino",
            CorreoPrincipal = "xeyatester@gmail.com",
            TelefonoMovil = "+51 999 999 999",
            TipoContratacion = "CAS",
            FechaContratacion = new DateOnly(2015, 3, 9),
            Cargo = "Administrador de Recursos",
            Entidad = "011 Ministerio de Salud"
        });
    }
}
