using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OlapCheck.Models;
using OlapCheck.Providers.OlapProviders;

namespace OlapCheck.Controllers;

public class HomeController(ILogger<HomeController> logger, ISampleOlapProvider olapProvider) : Controller
{
    public IActionResult Index()
    {
        OlapModel model = new()
        {
            WebGrid = olapProvider.ConfigureOlap()
        };
        return View(model);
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