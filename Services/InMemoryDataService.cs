using CitasMedicasApp.Models;

namespace CitasMedicasApp.Services
{
    /// <summary>
    /// Repositorio en memoria que actúa como fuente de datos para la demo.
    /// En un proyecto real se reemplazaría por un DbContext de Entity Framework.
    /// </summary>
    public class InMemoryDataService
    {
        private static int _pacienteIdCounter = 4;
        private static int _citaIdCounter = 4;

        // ── Datos semilla de Pacientes ──────────────────────────────────────
        private static readonly List<Paciente> _pacientes = new()
        {
            new Paciente
            {
                Id = 1,
                NumeroDocumento = "1061234567",
                NombresApellidos = "Ana María López Gómez",
                Celular = "3101234567",
                Genero = "Mujer",
                FechaNacimiento = new DateTime(1990, 5, 14),
                CorreoElectronico = "ana.lopez@email.com"
            },
            new Paciente
            {
                Id = 2,
                NumeroDocumento = "1098765432",
                NombresApellidos = "Carlos Andrés Martínez",
                Celular = "3209876543",
                Genero = "Hombre",
                FechaNacimiento = new DateTime(1985, 11, 3),
                CorreoElectronico = "carlos.martinez@email.com"
            },
            new Paciente
            {
                Id = 3,
                NumeroDocumento = "1055432109",
                NombresApellidos = "Laura Fernanda Ríos",
                Celular = "3156789012",
                Genero = "Mujer",
                CorreoElectronico = null
            }
        };

        // ── Datos semilla de Citas ──────────────────────────────────────────
        private static readonly List<Cita> _citas = new()
        {
            new Cita
            {
                Id = 1,
                PacienteId = 1,
                Medico = "Dr. Jorge Salcedo",
                FechaHora = DateTime.Today.AddDays(1).AddHours(9),
                Estado = "Pendiente",
                Notas = "Control mensual"
            },
            new Cita
            {
                Id = 2,
                PacienteId = 2,
                Medico = "Dra. Sandra Muñoz",
                FechaHora = DateTime.Today.AddDays(2).AddHours(10).AddMinutes(30),
                Estado = "Confirmada",
                Notas = null
            },
            new Cita
            {
                Id = 3,
                PacienteId = 3,
                Medico = "Dr. Jorge Salcedo",
                FechaHora = DateTime.Today.AddDays(3).AddHours(11),
                Estado = "Pendiente",
                Notas = "Primera vez"
            }
        };

        // ── CRUD Pacientes ──────────────────────────────────────────────────

        public List<Paciente> GetAllPacientes() => _pacientes.ToList();

        public Paciente? GetPacienteById(int id) =>
            _pacientes.FirstOrDefault(p => p.Id == id);

        public void AddPaciente(Paciente paciente)
        {
            paciente.Id = _pacienteIdCounter++;
            _pacientes.Add(paciente);
        }

        public bool UpdatePaciente(Paciente paciente)
        {
            var existing = _pacientes.FirstOrDefault(p => p.Id == paciente.Id);
            if (existing == null) return false;

            existing.NumeroDocumento = paciente.NumeroDocumento;
            existing.NombresApellidos = paciente.NombresApellidos;
            existing.Celular = paciente.Celular;
            existing.Genero = paciente.Genero;
            existing.FechaNacimiento = paciente.FechaNacimiento;
            existing.CorreoElectronico = paciente.CorreoElectronico;
            return true;
        }

        public bool DeletePaciente(int id)
        {
            var paciente = _pacientes.FirstOrDefault(p => p.Id == id);
            if (paciente == null) return false;
            _pacientes.Remove(paciente);
            // Eliminar citas asociadas
            _citas.RemoveAll(c => c.PacienteId == id);
            return true;
        }

        // ── CRUD Citas ──────────────────────────────────────────────────────

        public List<Cita> GetAllCitas()
        {
            return _citas.Select(c =>
            {
                c.Paciente = _pacientes.FirstOrDefault(p => p.Id == c.PacienteId);
                return c;
            }).ToList();
        }

        public Cita? GetCitaById(int id)
        {
            var cita = _citas.FirstOrDefault(c => c.Id == id);
            if (cita != null)
                cita.Paciente = _pacientes.FirstOrDefault(p => p.Id == cita.PacienteId);
            return cita;
        }

        public void AddCita(Cita cita)
        {
            cita.Id = _citaIdCounter++;
            _citas.Add(cita);
        }

        public bool UpdateCita(Cita cita)
        {
            var existing = _citas.FirstOrDefault(c => c.Id == cita.Id);
            if (existing == null) return false;

            existing.PacienteId = cita.PacienteId;
            existing.Medico = cita.Medico;
            existing.FechaHora = cita.FechaHora;
            existing.Estado = cita.Estado;
            existing.Notas = cita.Notas;
            return true;
        }

        public bool DeleteCita(int id)
        {
            var cita = _citas.FirstOrDefault(c => c.Id == id);
            if (cita == null) return false;
            _citas.Remove(cita);
            return true;
        }
    }
}
