using Microsoft.AspNetCore.Mvc;

namespace HolaMundoMVC.Controllers
{
    public class ProductosController : Controller
    {
        public IActionResult ListadoProductos()
        {
            return View();
        }
    }
}
