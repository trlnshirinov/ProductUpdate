using FiorelloMVCProject.Data;
using FiorelloMVCProject.Models;
using FiorelloMVCProject.Services.Interfaces;
using FiorelloMVCProject.ViewsModel.Slider;
using FiorelloMVCProject.ViewsModel.SliderInfo;
using Microsoft.EntityFrameworkCore;

namespace FiorelloMVCProject.Services
{
    public class SliderService : ISliderService
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;
        public SliderService(ApplicationDbContext context,IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task CreateAsync(SliderCreateVM model)
        {
            var fileName = _fileService.GenerateUniqueFileName(model.Image.FileName);
            var path = _fileService.GeneratePath("assets/img", fileName);
            await _fileService.UploadAsync(model.Image, path);
            Slider slider = new Slider
            {
                Image = fileName
            };
            await _context.Sliders.AddAsync(slider);
            await _context.SaveChangesAsync(); 
        }

        public async Task DeleteAsync(int id)
        {
            var slider = await _context.Sliders.FindAsync(id);
            string oldPath = _fileService.GeneratePath("assets/img", slider.Image);
            _fileService.Delete(oldPath);
            _context.Sliders.Remove(slider);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<SliderVM>> GetAllAdminAsync()
        {
            var sliders = await _context.Sliders
                .Select(s => new SliderVM
                {
                    Image = s.Image,
                    Id = s.Id,
                    CreatedDate = s.CreatedDate
                })
                .ToListAsync();
            return sliders;
        }

        public async Task<IEnumerable<SliderUIVM>> GetAllAsync()
        {
            List<SliderUIVM> sliders = await _context.Sliders
                .Select(s => new SliderUIVM
                {
                    Image = s.Image
                })
                .ToListAsync();
            return sliders;
        }

        public async Task<SliderDetailVM> GetByIdAsync(int id)
        {
            var slider = await _context.Sliders.FindAsync(id);
            return new SliderDetailVM
            {
                Id = slider.Id,
                Image = slider.Image,
                CreatedDate = slider.CreatedDate
            };
        }

        public async Task UpdateAsync(int id, SliderUpdateVM model)
        {
            var slider = await _context.Sliders.FindAsync(id);
            string oldPath = _fileService.GeneratePath("assets/img", slider.Image);
            _fileService.Delete(oldPath);

            var fileName = _fileService.GenerateUniqueFileName(model.NewImage.FileName);
            var path = _fileService.GeneratePath("assets/img", fileName);
            await _fileService.UploadAsync(model.NewImage, path);
            slider.Image = fileName;
            await _context.SaveChangesAsync();
        }
    }
}
