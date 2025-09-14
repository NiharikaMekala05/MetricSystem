using Microsoft.AspNetCore.Mvc;
using MetricSystem.Models;

namespace MetricSystem.Controllers
{
    public class ConversionController : Controller
    {
        [HttpGet("/Conversion/Fahrenheit")]
        public IActionResult Fahrenheit() => View("~/Views/Conversion/Fahrenheit.cshtml", new FahrenheitViewModel());
        [HttpPost("/Conversion/Fahrenheit")]
        public IActionResult Fahrenheit(FahrenheitViewModel m)
        {
            if (m.Fahrenheit.HasValue)
            {
                m.Celsius = Math.Round((m.Fahrenheit.Value - 32d) * 5d / 9d, 2);
                ModelState.Remove(nameof(FahrenheitViewModel.Celsius));
            }
            return View("~/Views/Conversion/Fahrenheit.cshtml", m);
        }
    }
}
