using FiorelloMVCProject.Models;
using FiorelloMVCProject.ViewsModel.Slider;
using FiorelloMVCProject.ViewsModel.SliderInfo;

namespace FiorelloMVCProject.Services.Interfaces
{
    public interface ISliderService
    {
        Task<IEnumerable<SliderUIVM>> GetAllAsync();
        Task<IEnumerable<SliderVM>> GetAllAdminAsync();
        Task CreateAsync(SliderCreateVM model);
        Task DeleteAsync(int id);
        Task<SliderDetailVM> GetByIdAsync(int id);
        Task UpdateAsync(int id, SliderUpdateVM model);
    }
}
