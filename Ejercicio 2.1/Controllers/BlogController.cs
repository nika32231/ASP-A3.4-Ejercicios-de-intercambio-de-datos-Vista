using Microsoft.AspNetCore.Mvc;

namespace Ejercicio_2._1.Controllers
{
    public class BlogController : Controller
    {
        // GET: /Blog/Articulo/5
        public IActionResult Articulo(int id)
        {
            ViewBag.Mensaje = $"Cargando artículo ID: {id}";
            return View();
        }
    }
}