using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Ejercicio_3._1.Models;

namespace Ejercicio_3._1.Controllers
{
    public class UsuariosController : Controller
    {
        // Lista en memoria para fines de práctica.
        // Nota: se perderá cuando la aplicación se reinicie.
        private static readonly List<UsuarioModel> _usuarios = new List<UsuarioModel>();

        // GET: /Usuarios/ListadoUsuarios
        public IActionResult ListadoUsuarios()
        {
            // Pasamos la lista de usuarios a la vista.
            return View(_usuarios);
        }

        // GET: /Usuarios/CrearUsuario
        [HttpGet]
        public IActionResult CrearUsuario()
        {
            return View();
        }

        // POST: /Usuarios/CrearUsuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CrearUsuario(UsuarioModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Añadimos una nueva instancia a la lista (para evitar referencias inesperadas).
            _usuarios.Add(new UsuarioModel
            {
                Nombre = model.Nombre,
                Email = model.Email
            });

            TempData["MensajeExito"] = "Usuario creado correctamente.";

            return RedirectToAction(nameof(ListadoUsuarios));
        }
    }
}