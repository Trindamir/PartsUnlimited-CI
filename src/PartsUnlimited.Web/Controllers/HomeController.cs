using Microsoft.AspNetCore.Mvc;
using PartsUnlimited.Web.Services;

namespace PartsUnlimited.Web.Controllers;

public class HomeController : Controller
{
    private readonly IProductCatalog _catalog;

    public HomeController(IProductCatalog catalog) => _catalog = catalog;

    public IActionResult Index() => View(_catalog.GetAll());

    public IActionResult Error() => Content("Произошла ошибка при обработке запроса.");
}
