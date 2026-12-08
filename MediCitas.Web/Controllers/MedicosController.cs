using MediCitas.Web.Data;
using MediCitas.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediCitas.Web.Controllers;

public class MedicosController : Controller
{
    private readonly AppDbContext _context;

    public MedicosController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var medicos = await _context.Medicos.OrderBy(m => m.NombreCompleto).ToListAsync();
        return View(medicos);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Medico medico)
    {
        if (!ModelState.IsValid) return View(medico);

        _context.Medicos.Add(medico);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Médico registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActivo(int id)
    {
        var medico = await _context.Medicos.FindAsync(id);
        if (medico is not null)
        {
            medico.Activo = !medico.Activo;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
