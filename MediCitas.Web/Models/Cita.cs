using System.ComponentModel.DataAnnotations;

namespace MediCitas.Web.Models;

public enum EstadoCita
{
    Programada = 0,
    Completada = 1,
    Cancelada = 2
}

public class Cita
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un paciente.")]
    [Display(Name = "Paciente")]
    public int PacienteId { get; set; }
    public Paciente? Paciente { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un médico.")]
    [Display(Name = "Médico")]
    public int MedicoId { get; set; }
    public Medico? Medico { get; set; }

    [Required(ErrorMessage = "La fecha y hora son obligatorias.")]
    [Display(Name = "Fecha y Hora")]
    public DateTime FechaHora { get; set; }

    [Required(ErrorMessage = "El motivo de la consulta es obligatorio.")]
    [StringLength(250)]
    public string Motivo { get; set; } = string.Empty;

    public EstadoCita Estado { get; set; } = EstadoCita.Programada;

    [StringLength(500)]
    public string? Notas { get; set; }
}
