using FiorelloMVCProject.ViewsModel.Category;

namespace FiorelloMVCProject.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryUIVM>> GetAllAsync();
        Task<IEnumerable<CategoryVM>> GetAllAdminAsync();
        Task<CategoryDetailVM> GetByIdAsync(int? id);
        Task<bool> IsExistAsync(string name);
        Task UpdateAsync (int id, CategoryUpdateVM model);
    }
}
