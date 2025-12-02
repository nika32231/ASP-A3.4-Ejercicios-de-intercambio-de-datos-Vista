using Microsoft.AspNetCore.Mvc;

namespace MiMvcApp.Controllers
{
    public class BlogController : Controller
    {
        // Ejercicio 2.1: pasar id vía ruta/query (GET)
        public IActionResult Articulo(int id)
        {
            ViewBag.Mensaje = $"Cargando artículo ID: {id}";
            return View();
        }
    }
}