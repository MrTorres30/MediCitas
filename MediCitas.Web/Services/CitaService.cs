using MediCitas.Web.Data;
using MediCitas.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace MediCitas.Web.Services;

public class CitaService
{
    private readonly AppDbContext _context;

    public CitaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Ok, string? Error)> AgendarCitaAsync(Cita cita)
    {
        if (cita.FechaHora <= DateTime.Now)
        {
            return (false, "La fecha y hora de la cita deben ser futuras.");
        }

        var medico = await _context.Medicos.FindAsync(cita.MedicoId);
        if (medico is null || !medico.Activo)
        {
            return (false, "El médico seleccionado no está disponible.");
        }

        bool horarioOcupado = await _context.Citas.AnyAsync(c =>
            c.MedicoId == cita.MedicoId &&
            c.Estado == EstadoCita.Programada &&
            c.FechaHora == cita.FechaHora);

        if (horarioOcupado)
        {
            return (false, "El médico ya tiene una cita programada en ese horario.");
        }

        cita.Estado = EstadoCita.Programada;
        _context.Citas.Add(cita);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<bool> CambiarEstadoAsync(int citaId, EstadoCita nuevoEstado)
    {
        var cita = await _context.Citas.FindAsync(citaId);
        if (cita is null) return false;

        cita.Estado = nuevoEstado;
        await _context.SaveChangesAsync();
        return true;
    }
}
