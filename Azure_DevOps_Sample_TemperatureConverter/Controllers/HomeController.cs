using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TemperatureConverter.Models;

namespace TemperatureConverter.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        //模擬修復登入錯誤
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

    [HttpGet]
    public IActionResult CelsiusToFahrenheit()
    {

        var model = new CelsiusToFahrenheitModel
        {
            Celsius = 0
        };
        model.ConvertToFahrenheit();
        return View(model);
    }

    [HttpPost]
    public IActionResult CelsiusToFahrenheit(double celsius)
    {
        var model = new CelsiusToFahrenheitModel
        {
            Celsius = celsius
        };
        model.ConvertToFahrenheit();
        return View(model);
    }

    [HttpGet]
    public IActionResult FahrenheitToCelsius()
    {
        var model = new FahrenheitToCelsiusModel
        {
            Fahrenheit = 0
        };
        model.ConvertToCelsius();
        return View(model);
    }

    [HttpPost]
    public IActionResult FahrenheitToCelsius(double fahrenheit)
    {
        var model = new FahrenheitToCelsiusModel
        {
            Fahrenheit = fahrenheit
        };
        model.ConvertToCelsius();
        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
