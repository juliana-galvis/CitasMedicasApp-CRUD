using CitasMedicasApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace CitasMedicasApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly InMemoryDataService _dataService;

        public HomeController(InMemoryDataService dataService)
        {
            _dataService = dataService;
        }

        public IActionResult Index()
        {
            ViewBag.TotalPacientes = _dataService.GetAllPacientes().Count;
            ViewBag.TotalCitas = _dataService.GetAllCitas().Count;
            ViewBag.CitasPendientes = _dataService.GetAllCitas().Count(c => c.Estado == "Pendiente");
            ViewBag.CitasHoy = _dataService.GetAllCitas()
                .Count(c => c.FechaHora.Date == DateTime.Today);
            return View();
        }
    }
}
