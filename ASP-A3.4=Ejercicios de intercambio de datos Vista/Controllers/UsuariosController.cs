using Microsoft.AspNetCore.Mvc;
using MiMvcApp.Models;

namespace MiMvcApp.Controllers
{
    public class UsuariosController : Controller
    {
        // Ejercicio 3.1: CrearUsuario (POST) usa TempData y redirige a ListadoUsuarios
        [HttpPost]
        public IActionResult CrearUsuario(UsuarioModel model)
        {
            // Simular creación...
            TempData["MensajeExito"] = "Usuario creado correctamente.";
            return RedirectToAction("ListadoUsuarios");
        }

        // GET ListadoUsuarios
        public IActionResult ListadoUsuarios()
        {
            return View();
        }
    }
}