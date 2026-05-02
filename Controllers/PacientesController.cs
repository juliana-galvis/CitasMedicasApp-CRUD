using CitasMedicasApp.Models;
using CitasMedicasApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace CitasMedicasApp.Controllers
{
    public class PacientesController : Controller
    {
        private readonly InMemoryDataService _dataService;

        public PacientesController(InMemoryDataService dataService)
        {
            _dataService = dataService;
        }

        // GET: /Pacientes
        public IActionResult Index()
        {
            var pacientes = _dataService.GetAllPacientes();
            return View(pacientes);
        }

        // GET: /Pacientes/Details/5
        public IActionResult Details(int id)
        {
            var paciente = _dataService.GetPacienteById(id);
            if (paciente == null) return NotFound();
            return View(paciente);
        }

        // GET: /Pacientes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Pacientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Paciente paciente)
        {
            if (ModelState.IsValid)
            {
                _dataService.AddPaciente(paciente);
                TempData["Success"] = "Paciente creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(paciente);
        }

        // GET: /Pacientes/Edit/5
        public IActionResult Edit(int id)
        {
            var paciente = _dataService.GetPacienteById(id);
            if (paciente == null) return NotFound();
            return View(paciente);
        }

        // POST: /Pacientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Paciente paciente)
        {
            if (id != paciente.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                _dataService.UpdatePaciente(paciente);
                TempData["Success"] = "Paciente actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(paciente);
        }

        // GET: /Pacientes/Delete/5
        public IActionResult Delete(int id)
        {
            var paciente = _dataService.GetPacienteById(id);
            if (paciente == null) return NotFound();
            return View(paciente);
        }

        // POST: /Pacientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _dataService.DeletePaciente(id);
            TempData["Success"] = "Paciente eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
