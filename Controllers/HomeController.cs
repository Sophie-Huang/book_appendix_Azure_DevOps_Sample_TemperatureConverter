using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TemperatureConverter.Models;

namespace TemperatureConverter.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult CelsiusToFahrenheit()
    {
        var model = new CelsiusToFahrenheitModel
            {
                Celsius = 0
            };
            model.ConvertToFahrenheit();
            return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
