using System.ComponentModel.DataAnnotations;

namespace CitasMedicasApp.Models
{
    public class Cita
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El paciente es obligatorio.")]
        [Display(Name = "Paciente")]
        public int PacienteId { get; set; }

        public Paciente? Paciente { get; set; }

        [Required(ErrorMessage = "El médico/terapista es obligatorio.")]
        [Display(Name = "Médico / Terapista")]
        public string Medico { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha y hora son obligatorias.")]
        [Display(Name = "Fecha y Hora")]
        [DataType(DataType.DateTime)]
        public DateTime FechaHora { get; set; }

        [Display(Name = "Estado")]
        public string Estado { get; set; } = "Pendiente";

        [Display(Name = "Notas")]
        public string? Notas { get; set; }
    }
}
