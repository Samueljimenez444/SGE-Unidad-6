using Microsoft.AspNetCore.Mvc;
using System;

namespace HolaHoraMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var horaActual = DateTime.Now;
            var esMediodia = horaActual.Hour >= 12;

            ViewBag.Hora = horaActual.ToString("HH:mm");
            ViewBag.EsMediodia = esMediodia ? "Sí" : "No";

            return View();
        }
    }
}
