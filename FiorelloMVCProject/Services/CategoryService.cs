using FiorelloMVCProject.Data;
using FiorelloMVCProject.Services.Interfaces;
using FiorelloMVCProject.ViewsModel.Category;
using Microsoft.EntityFrameworkCore;

namespace FiorelloMVCProject.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;
        public CategoryService(ApplicationDbContext context)
        {
            
            _context = context;
        }

        public async Task<IEnumerable<CategoryVM>> GetAllAdminAsync()
        {
            var categories = await _context.Categories.Select(c => new CategoryVM
            {
                Id = c.Id,
                Name = c.Name,
                CreatedDate = c.CreatedDate
            }).ToListAsync();
            return categories;
        }

        public async Task<IEnumerable<CategoryUIVM>> GetAllAsync()
        {
            var categories =await _context.Categories.Select(c => new CategoryUIVM
            {
                Id = c.Id,
                Name = c.Name
            }).ToListAsync();

            return categories;
        }

        public async Task<CategoryDetailVM> GetByIdAsync(int? id)
        {
            var category = await _context.Categories.Select(c => new CategoryDetailVM
            {
                Id = c.Id,
                Name = c.Name,
                CreatedDate = c.CreatedDate
            }).FirstOrDefaultAsync(m => m.Id == id);
            return category;
        }

        public async Task<bool> IsExistAsync(string name)
        {
            var isExist = await _context.Categories.AnyAsync(c => c.Name.ToLower().Trim() == name.ToLower().Trim());
            return isExist;
        }

        public async Task UpdateAsync(int id, CategoryUpdateVM model)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category != null)
            {
                category.Name = model.Name;
                await _context.SaveChangesAsync();
            }
        }
    }
}
