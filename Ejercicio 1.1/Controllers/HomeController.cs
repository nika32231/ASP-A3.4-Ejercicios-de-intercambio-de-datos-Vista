using Ejercicio_1._1.Models;
using Microsoft.AspNetCore.Mvc;

namespace MiProyecto.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Perfil()
        {
            var model = new PerfilViewModel
            {
                Nombre = "Veronica Tello Nozal",
                Email = "veronica.tellonozal.23@campusfp.es",
                EsAdmin = true
            };
            return View(model);
        }
    }
}