using Microsoft.AspNetCore.Mvc;
using Ejercicio_1._2.Models;
using System;

namespace MiProyecto.Controllers
{
    public class HomeController : Controller
    {
        // Otras acciones...

        public IActionResult Perfil()
        {
            // Datos ficticios para la práctica
            var model = new PerfilViewModel
            {
                Nombre = "Veronica Tello Nozal",
                Email = "veronica.tellonozal.23@campusfp.es",
                EsAdmin = true
            };

            // Datos auxiliares usando ViewBag y ViewData
            ViewBag.TituloPagina = "Mi Perfil de Usuario";
            ViewData["FechaActual"] = DateTime.Now.ToShortDateString();

            return View(model);
        }
    }
}