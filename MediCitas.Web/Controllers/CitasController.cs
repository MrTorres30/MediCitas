using MediCitas.Web.Data;
using MediCitas.Web.Models;
using MediCitas.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MediCitas.Web.Controllers;

public class CitasController : Controller
{
    private readonly AppDbContext _context;
    private readonly CitaService _citaService;

    public CitasController(AppDbContext context, CitaService citaService)
    {
        _context = context;
        _citaService = citaService;
    }

    public async Task<IActionResult> Index(EstadoCita? estado)
    {
        var query = _context.Citas
            .Include(c => c.Paciente)
            .Include(c => c.Medico)
            .AsQueryable();

        if (estado.HasValue)
        {
            query = query.Where(c => c.Estado == estado.Value);
        }

        ViewBag.EstadoFiltro = estado;
        var citas = await query.OrderBy(c => c.FechaHora).ToListAsync();
        return View(citas);
    }

    public async Task<IActionResult> Create()
    {
        await CargarListasAsync();
        return View(new Cita { FechaHora = DateTime.Today.AddDays(1).AddHours(10) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cita cita)
    {
        if (!ModelState.IsValid)
        {
            await CargarListasAsync();
            return View(cita);
        }

        var (ok, error) = await _citaService.AgendarCitaAsync(cita);
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error ?? "No se pudo agendar la cita.");
            await CargarListasAsync();
            return View(cita);
        }

        TempData["Success"] = "Cita agendada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, EstadoCita estado)
    {
        await _citaService.CambiarEstadoAsync(id, estado);
        TempData["Success"] = $"Estado de la cita actualizado a {estado}.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarListasAsync()
    {
        ViewBag.Pacientes = new SelectList(
            await _context.Pacientes.OrderBy(p => p.NombreCompleto).ToListAsync(),
            "Id", "NombreCompleto");
        ViewBag.Medicos = new SelectList(
            await _context.Medicos.Where(m => m.Activo).OrderBy(m => m.NombreCompleto).ToListAsync(),
            "Id", "NombreCompleto");
    }
}
