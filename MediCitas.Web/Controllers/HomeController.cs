using System.Diagnostics;
using MediCitas.Web.Data;
using MediCitas.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediCitas.Web.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalPacientes = await _context.Pacientes.CountAsync();
        ViewBag.TotalMedicos = await _context.Medicos.CountAsync(m => m.Activo);
        ViewBag.CitasProgramadas = await _context.Citas.CountAsync(c => c.Estado == EstadoCita.Programada);
        ViewBag.CitasCompletadas = await _context.Citas.CountAsync(c => c.Estado == EstadoCita.Completada);

        var proximasCitas = await _context.Citas
            .Include(c => c.Paciente)
            .Include(c => c.Medico)
            .Where(c => c.Estado == EstadoCita.Programada)
            .OrderBy(c => c.FechaHora)
            .Take(5)
            .ToListAsync();

        return View(proximasCitas);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
