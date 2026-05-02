using CitasMedicasApp.Models;
using CitasMedicasApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CitasMedicasApp.Controllers
{
    public class CitasController : Controller
    {
        private readonly InMemoryDataService _dataService;

        private static readonly List<string> Medicos = new()
        {
            "Dr. Jorge Salcedo",
            "Dra. Sandra Muñoz",
            "Dr. Ricardo Patiño",
            "Dra. Marcela Ortiz"
        };

        private static readonly List<string> Estados = new()
        {
            "Pendiente", "Confirmada", "Cancelada", "Completada"
        };

        public CitasController(InMemoryDataService dataService)
        {
            _dataService = dataService;
        }

        private void CargarSelectLists(int? pacienteSeleccionado = null)
        {
            ViewBag.Pacientes = new SelectList(
                _dataService.GetAllPacientes(), "Id", "NombresApellidos", pacienteSeleccionado);
            ViewBag.Medicos = new SelectList(Medicos);
            ViewBag.Estados = new SelectList(Estados);
        }

        // GET: /Citas
        public IActionResult Index()
        {
            var citas = _dataService.GetAllCitas();
            return View(citas);
        }

        // GET: /Citas/Details/5
        public IActionResult Details(int id)
        {
            var cita = _dataService.GetCitaById(id);
            if (cita == null) return NotFound();
            return View(cita);
        }

        // GET: /Citas/Create
        public IActionResult Create()
        {
            CargarSelectLists();
            return View();
        }

        // POST: /Citas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Cita cita)
        {
            if (ModelState.IsValid)
            {
                _dataService.AddCita(cita);
                TempData["Success"] = "Cita agendada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            CargarSelectLists(cita.PacienteId);
            return View(cita);
        }

        // GET: /Citas/Edit/5
        public IActionResult Edit(int id)
        {
            var cita = _dataService.GetCitaById(id);
            if (cita == null) return NotFound();
            CargarSelectLists(cita.PacienteId);
            return View(cita);
        }

        // POST: /Citas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Cita cita)
        {
            if (id != cita.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                _dataService.UpdateCita(cita);
                TempData["Success"] = "Cita actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            CargarSelectLists(cita.PacienteId);
            return View(cita);
        }

        // GET: /Citas/Delete/5
        public IActionResult Delete(int id)
        {
            var cita = _dataService.GetCitaById(id);
            if (cita == null) return NotFound();
            return View(cita);
        }

        // POST: /Citas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _dataService.DeleteCita(id);
            TempData["Success"] = "Cita eliminada correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
