using MediCitas.Web.Data;
using MediCitas.Web.Models;
using MediCitas.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace MediCitas.Tests;

public class CitaServiceTests
{
    private static AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new AppDbContext(options);

        context.Medicos.Add(new Medico { Id = 1, NombreCompleto = "Dra. Laura Méndez", Especialidad = "Medicina General", Activo = true });
        context.Pacientes.Add(new Paciente { Id = 1, NombreCompleto = "Juan Pérez", Cedula = "001-1234567-8", Telefono = "809-555-0201" });
        context.SaveChanges();

        return context;
    }

    [Fact]
    public async Task AgendarCitaAsync_DebePermitirCitaFuturaValida()
    {
        using var context = CreateInMemoryContext();
        var service = new CitaService(context);

        var cita = new Cita
        {
            PacienteId = 1,
            MedicoId = 1,
            FechaHora = DateTime.Now.AddDays(2),
            Motivo = "Consulta general"
        };

        var (ok, error) = await service.AgendarCitaAsync(cita);

        Assert.True(ok);
        Assert.Null(error);
        Assert.Equal(EstadoCita.Programada, cita.Estado);
    }

    [Fact]
    public async Task AgendarCitaAsync_DebeRechazarFechaPasada()
    {
        using var context = CreateInMemoryContext();
        var service = new CitaService(context);

        var cita = new Cita
        {
            PacienteId = 1,
            MedicoId = 1,
            FechaHora = DateTime.Now.AddHours(-2),
            Motivo = "Consulta"
        };

        var (ok, error) = await service.AgendarCitaAsync(cita);

        Assert.False(ok);
        Assert.Equal("La fecha y hora de la cita deben ser futuras.", error);
    }

    [Fact]
    public async Task AgendarCitaAsync_DebeRechazarHorarioOcupado()
    {
        using var context = CreateInMemoryContext();
        var service = new CitaService(context);
        var fecha = DateTime.Now.AddDays(3);

        await service.AgendarCitaAsync(new Cita { PacienteId = 1, MedicoId = 1, FechaHora = fecha, Motivo = "Primera cita" });
        var (ok, error) = await service.AgendarCitaAsync(new Cita { PacienteId = 1, MedicoId = 1, FechaHora = fecha, Motivo = "Segunda cita" });

        Assert.False(ok);
        Assert.Equal("El médico ya tiene una cita programada en ese horario.", error);
    }

    [Fact]
    public async Task CambiarEstadoAsync_DebeActualizarEstadoACompletada()
    {
        using var context = CreateInMemoryContext();
        var service = new CitaService(context);

        var cita = new Cita { PacienteId = 1, MedicoId = 1, FechaHora = DateTime.Now.AddDays(1), Motivo = "Control" };
        await service.AgendarCitaAsync(cita);

        var actualizado = await service.CambiarEstadoAsync(cita.Id, EstadoCita.Completada);
        var citaDb = await context.Citas.FindAsync(cita.Id);

        Assert.True(actualizado);
        Assert.Equal(EstadoCita.Completada, citaDb?.Estado);
    }
}
