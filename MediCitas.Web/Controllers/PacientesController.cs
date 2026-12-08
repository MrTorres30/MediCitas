using MediCitas.Web.Data;
using MediCitas.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediCitas.Web.Controllers;

public class PacientesController : Controller
{
    private readonly AppDbContext _context;

    public PacientesController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? q)
    {
        var query = _context.Pacientes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(p => p.NombreCompleto.Contains(q) || p.Cedula.Contains(q));
        }

        ViewBag.Busqueda = q;
        var pacientes = await query.OrderByDescending(p => p.FechaRegistro).ToListAsync();
        return View(pacientes);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Paciente paciente)
    {
        if (await _context.Pacientes.AnyAsync(p => p.Cedula == paciente.Cedula))
        {
            ModelState.AddModelError(nameof(Paciente.Cedula), "Ya existe un paciente registrado con esta cédula.");
        }

        if (!ModelState.IsValid) return View(paciente);

        paciente.FechaRegistro = DateTime.Now;
        _context.Pacientes.Add(paciente);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Paciente registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente is null) return NotFound();
        return View(paciente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Paciente paciente)
    {
        if (id != paciente.Id) return BadRequest();
        if (!ModelState.IsValid) return View(paciente);

        _context.Update(paciente);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Datos del paciente actualizados.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente is not null)
        {
            _context.Pacientes.Remove(paciente);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Paciente eliminado.";
        }
        return RedirectToAction(nameof(Index));
    }
}
