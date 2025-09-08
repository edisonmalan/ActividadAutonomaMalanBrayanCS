using System.Diagnostics;
using System.Threading.Tasks;
using MALAN_BRAYAN_ACTIVIDAD_AUTONOMA_CS.Models;
using MALAN_BRAYAN_ACTIVIDAD_AUTONOMA_CS.Services;
using Microsoft.AspNetCore.Mvc;

namespace MALAN_BRAYAN_ACTIVIDAD_AUTONOMA_CS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ProductService _productService;

        public HomeController(ILogger<HomeController> logger, ProductService productService)
        {
            _logger = logger;
            _productService = productService;
        }

        public async Task<IActionResult> Index(int page = 1, int pageSize = 8, string? category = null)
        {
            var model = await _productService.GetProductsPageAsync(page, pageSize, category);
            ViewBag.Categories = await _productService.GetCategoriesAsync();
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
}
