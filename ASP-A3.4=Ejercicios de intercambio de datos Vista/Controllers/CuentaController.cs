using Microsoft.AspNetCore.Mvc;
using MiMvcApp.Models;
using System;

namespace MiMvcApp.Controllers
{
    public class CuentaController : Controller
    {
        // Ejercicio 1.1 y 1.2: Perfil (ViewModel + ViewBag/ViewData)
        public IActionResult Perfil()
        {
            var model = new PerfilViewModel
            {
                Nombre = "Nika Ejemplo",
                Email = "nika@example.com",
                EsAdmin = true
            };

            ViewBag.TituloPagina = "Mi Perfil de Usuario";
            ViewData["FechaActual"] = DateTime.Now.ToShortDateString();

            return View(model);
        }

        // Ejercicio 2.2: Login GET
        public IActionResult Login()
        {
            return View();
        }

        // Ejercicio 2.2: Login POST (model binding)
        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (string.Equals(model.Usuario, "admin", StringComparison.OrdinalIgnoreCase))
            {
                // redirige a Perfil (ejercicio 1.1)
                return RedirectToAction("Perfil");
            }

            ModelState.AddModelError(string.Empty, "Credenciales inválidas.");
            return View(model);
        }
    }
}