using FiorelloMVCProject.Models;
using FiorelloMVCProject.Services.Interfaces;
using FiorelloMVCProject.ViewsModel.Slider;
using Microsoft.AspNetCore.Mvc;

namespace FiorelloMVCProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly ISliderService _sliderService;
        public SliderController(ISliderService sliderService)
        {

            _sliderService = sliderService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var slider = await _sliderService.GetAllAdminAsync();
            return View(slider);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(SliderCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            await _sliderService.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {

            await _sliderService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var slider = await _sliderService.GetByIdAsync(id);
            return View(slider);
        }
        [HttpGet]

        public async Task<IActionResult> Update(int id)
        {
            if (id == null) return BadRequest();
            var slider = await _sliderService.GetByIdAsync(id);
            if (slider == null) return NotFound();
            return View(new SliderUpdateVM { Image = slider.Image });
        }
        [HttpPost]
        public async Task<IActionResult> Update(int? id, SliderUpdateVM model)
        {
            if (id == null) return BadRequest();
            var slider = await _sliderService.GetByIdAsync(id.Value);
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            await _sliderService.UpdateAsync(id.Value, model);
            return RedirectToAction(nameof(Index));
        }
    }
}
