using Microsoft.AspNetCore.Mvc;
using Ejercicio_2._2.Models;

namespace Ejercicio_2._2.Controllers
{
    public class AccountController : Controller
    {
        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginModel model)
        {
            if (model == null)
            {
                ModelState.AddModelError(string.Empty, "Datos del formulario inválidos.");
                return View(model);
            }

            if (model.Usuario == "admin" && model.Contrasena == "1234")
            {
                return RedirectToAction("Perfil", "Home");
            }

            ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
            return View(model);
        }
    }
}