using FiorelloMVCProject.ViewsModel.Product;

namespace FiorelloMVCProject.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductUIVM>> GetAllAsync();
        Task<ProductDetailVM?> GetByIdAsync(int id);
        Task<IEnumerable<ProductVM>> GetAllAdminAsync();
        Task CreateAsync(ProductCreateVM model);
        Task UpdateAsync(int id, ProductUpdateVM model);
        Task SetMainImageAsync(int productId, int imageId);
        Task DeleteImageAsync(int productId, int imageId);
    }
}
