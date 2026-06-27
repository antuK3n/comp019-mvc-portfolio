using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortfolioMVC.Models;

namespace PortfolioMVC.Controllers;

public class HomeController : Controller
{
    // Landing / hero page
    public IActionResult Index()
    {
        return View();
    }

    // About the photographer
    public IActionResult About()
    {
        return View();
    }

    // Photo gallery (front-end only, placeholder images)
    public IActionResult Gallery()
    {
        return View();
    }

    // Contact form (front-end only — no back-end logic)
    public IActionResult Contact()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
