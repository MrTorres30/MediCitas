using MediCitas.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace MediCitas.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<Medico> Medicos => Set<Medico>();
    public DbSet<Cita> Citas => Set<Cita>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Paciente>()
            .HasIndex(p => p.Cedula)
            .IsUnique();
    }

    public static void Seed(AppDbContext context)
    {
        context.Database.EnsureCreated();

        if (!context.Medicos.Any())
        {
            context.Medicos.AddRange(
                new Medico { NombreCompleto = "Dra. Laura Méndez", Especialidad = "Medicina General", Telefono = "809-555-0101", Activo = true },
                new Medico { NombreCompleto = "Dr. Carlos Santana", Especialidad = "Cardiología", Telefono = "809-555-0102", Activo = true },
                new Medico { NombreCompleto = "Dra. Sofía Núñez", Especialidad = "Pediatría", Telefono = "809-555-0103", Activo = true }
            );
            context.SaveChanges();
        }

        if (!context.Pacientes.Any())
        {
            context.Pacientes.AddRange(
                new Paciente { NombreCompleto = "Juan Pérez", Cedula = "001-1234567-8", Telefono = "809-555-0201", Email = "juan.perez@email.com" },
                new Paciente { NombreCompleto = "María Gómez", Cedula = "001-7654321-0", Telefono = "809-555-0202", Email = "maria.gomez@email.com" }
            );
            context.SaveChanges();
        }

        if (!context.Citas.Any())
        {
            var paciente = context.Pacientes.First();
            var medico = context.Medicos.First();
            context.Citas.Add(new Cita
            {
                PacienteId = paciente.Id,
                MedicoId = medico.Id,
                FechaHora = DateTime.Today.AddDays(1).AddHours(9),
                Motivo = "Chequeo general anual",
                Estado = EstadoCita.Programada
            });
            context.SaveChanges();
        }
    }
}
