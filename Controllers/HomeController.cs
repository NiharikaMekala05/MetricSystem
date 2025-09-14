using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MetricSystem.Models;

namespace MetricSystem.Controllers;

public class HomeController : Controller
{
   private readonly ILogger<HomeController> _logger;

public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }
    [HttpGet]
public IActionResult Index() => View(new FahrenheitViewModel());

    [HttpPost]
public IActionResult Index(FahrenheitViewModel model)
    {
    if (!ModelState.IsValid)
    {
        return View(model);
    }

    {
        double c = model.ConvertTemperature();

        model.Celsius = c;

        ViewBag.CelsiusValue = c;

        ModelState.Remove(nameof(FahrenheitViewModel.Celsius));
        return View(model);
    }
    }
 public IActionResult Privacy()
    {
        return View();
    }

 [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}


