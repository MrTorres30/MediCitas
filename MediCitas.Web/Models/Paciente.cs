using System.ComponentModel.DataAnnotations;

namespace MediCitas.Web.Models;

public class Paciente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(120)]
    [Display(Name = "Nombre Completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "La cédula es obligatoria.")]
    [StringLength(20)]
    [Display(Name = "Cédula")]
    public string Cedula { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [Phone(ErrorMessage = "Formato de teléfono inválido.")]
    [StringLength(20)]
    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Correo electrónico inválido.")]
    [StringLength(120)]
    [Display(Name = "Correo Electrónico")]
    public string? Email { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
}
