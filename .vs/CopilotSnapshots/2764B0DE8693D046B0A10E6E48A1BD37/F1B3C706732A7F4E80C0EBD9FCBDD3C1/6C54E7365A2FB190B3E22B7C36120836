using FiorelloMVCProject.ViewsModel.Product;

namespace FiorelloMVCProject.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductUIVM>> GetAllAsync();
        Task<ProductDetailVM?> GetByIdAsync(int id);
        Task<IEnumerable<ProductVM>> GetAllAdminAsync();
    }
}
