using Microsoft.AspNetCore.Mvc;

namespace MVCProject.Controllers;

public class TablesController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}