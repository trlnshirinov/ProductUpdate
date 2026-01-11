using FiorelloMVCProject.Services.Interfaces;
using FiorelloMVCProject.ViewsModel.Category;
using Microsoft.AspNetCore.Mvc;

namespace FiorelloMVCProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllAdminAsync();
            return View(categories);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null) return NotFound();
            var category = await _categoryService.GetByIdAsync(id.Value);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id == null) return BadRequest();
            var category = await _categoryService.GetByIdAsync(id.Value);
            if (category == null) return NotFound();
            return View(new CategoryUpdateVM { Name = category.Name});
        }

        [HttpPost]
        public async Task<IActionResult> Update(int? id, CategoryUpdateVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (id == null) return BadRequest();
            var category = await _categoryService.GetByIdAsync(id.Value);
            if (category == null) return NotFound();
            var isExist = await _categoryService.IsExistAsync(model.Name);
            if (isExist)
            {
                ModelState.AddModelError("Name", "This category name already exists.");
                return View(model);
            }
            await _categoryService.UpdateAsync(id.Value, model);
            return RedirectToAction(nameof(Index));
        }
    }
}
