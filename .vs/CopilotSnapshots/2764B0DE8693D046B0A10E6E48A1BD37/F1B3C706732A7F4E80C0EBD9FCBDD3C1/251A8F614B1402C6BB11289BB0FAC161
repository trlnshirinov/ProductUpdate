using FiorelloMVCProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FiorelloMVCProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IProductService _prodyctService;
        public ProductController(IProductService productService)
        {
            _prodyctService = productService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _prodyctService.GetAllAdminAsync();
            return View(products);
        }
    }
}
