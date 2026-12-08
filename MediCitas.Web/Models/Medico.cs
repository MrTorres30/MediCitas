using System.ComponentModel.DataAnnotations;

namespace MediCitas.Web.Models;

public class Medico
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del médico es obligatorio.")]
    [StringLength(120)]
    [Display(Name = "Nombre Completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "La especialidad es obligatoria.")]
    [StringLength(80)]
    public string Especialidad { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Formato de teléfono inválido.")]
    [StringLength(20)]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    public bool Activo { get; set; } = true;

    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
}
