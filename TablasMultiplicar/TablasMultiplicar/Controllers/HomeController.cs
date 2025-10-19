using Microsoft.AspNetCore.Mvc;

namespace TablaMultiplicacionesMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult TablaMultiplicaciones()
        {
            return View();
        }
    }
}
