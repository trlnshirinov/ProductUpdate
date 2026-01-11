using FiorelloMVCProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using FiorelloMVCProject.ViewsModel.Product;

namespace FiorelloMVCProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly IProductService _prodyctService;
        private readonly ICategoryService _categoryService;
        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _prodyctService = productService;
            _categoryService = categoryService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _prodyctService.GetAllAdminAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _category_service_getall();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _category_service_getall();
                return View(model);
            }

            await _prodyctService.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _prodyct_service_getbyid(id);
            if (product == null) return NotFound();

            ViewBag.Categories = await _category_service_getall();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductUpdateVM model, IFormFile[]? Photos)
        {
            // Ensure uploaded files bind to model
            if (Photos != null && Photos.Length > 0)
            {
                model.Photos = Photos;
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _category_service_getall();
                var product = await _prodyct_service_getbyid(id);
                return View(product);
            }

            await _prodyctService.UpdateAsync(id, model);
            return RedirectToAction(nameof(Edit), new { id = id });
        }

        // helper to get categories
        private async Task<IEnumerable<object>> _category_service_getall()
        {
            return (IEnumerable<object>)(await _categoryService.GetAllAsync());
        }

        private async Task<ProductDetailVM?> _prodyct_service_getbyid(int id)
        {
            return await _prodyctService.GetByIdAsync(id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetMainImage(int productId, int imageId)
        {
            await _prodyctService.SetMainImageAsync(productId, imageId);
            return RedirectToAction(nameof(Edit), new { id = productId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteImage(int productId, int imageId)
        {
            await _prodyctService.DeleteImageAsync(productId, imageId);
            return RedirectToAction(nameof(Edit), new { id = productId });
        }
    }
}
