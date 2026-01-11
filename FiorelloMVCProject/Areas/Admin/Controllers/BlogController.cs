using FiorelloMVCProject.Services.Interfaces;
using FiorelloMVCProject.ViewsModel.Blog;
using Microsoft.AspNetCore.Mvc;

namespace FiorelloMVCProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BlogController : Controller
    {
        private readonly IBlogService _blogService;
        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var blogs = await _blogService.GetAllAdminAsync();
            return View(blogs);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(BlogCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            await _blogService.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }
    }
}
