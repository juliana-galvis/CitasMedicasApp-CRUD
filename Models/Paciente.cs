using System.ComponentModel.DataAnnotations;

namespace CitasMedicasApp.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El número de documento es obligatorio.")]
        [Display(Name = "Número de Documento")]
        public string NumeroDocumento { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los nombres son obligatorios.")]
        [Display(Name = "Nombres y Apellidos")]
        public string NombresApellidos { get; set; } = string.Empty;

        [Required(ErrorMessage = "El celular es obligatorio.")]
        [Phone(ErrorMessage = "Formato de celular inválido.")]
        public string Celular { get; set; } = string.Empty;

        [Required(ErrorMessage = "El género es obligatorio.")]
        [Display(Name = "Género")]
        public string Genero { get; set; } = string.Empty;

        [Display(Name = "Fecha de Nacimiento")]
        [DataType(DataType.Date)]
        public DateTime? FechaNacimiento { get; set; }

        [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
        [Display(Name = "Correo Electrónico")]
        public string? CorreoElectronico { get; set; }
    }
}
