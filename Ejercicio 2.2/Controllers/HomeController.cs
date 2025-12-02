using Microsoft.AspNetCore.Mvc;
using Ejercicio_2._2.Models;
using System;

namespace Ejercicio_2._2.Controllers
{
    public class HomeController : Controller
    {
        // Acción Perfil (ej. ejercicio 1.1/1.2)
        public IActionResult Perfil()
        {
            var model = new PerfilViewModel
            {
                Nombre = "Veronica",
                Email = "veronica.tellonozal.23@campusfp.es",
                EsAdmin = true,
                Contrasena = "1234"
            };

            ViewBag.TituloPagina = "Mi Perfil de Usuario";
            ViewData["FechaActual"] = DateTime.Now.ToShortDateString();

            return View(model);
        }
    }
}