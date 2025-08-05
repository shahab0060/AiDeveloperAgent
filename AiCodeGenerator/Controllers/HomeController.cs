using System.Diagnostics;
using AiCodeGenerator.Extensions;
using AiCodeGenerator.Models;
using Microsoft.AspNetCore.Mvc;

namespace AiCodeGenerator.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View(new GenerateDto());
        }

        [HttpPost]
        public async Task<IActionResult> Index(GenerateDto generate)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(nameof(generate.Prompt), "pleasae insert the data");
                return View(generate);
            }
            await generate.Generate();
            //todo generate files
            return View();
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
