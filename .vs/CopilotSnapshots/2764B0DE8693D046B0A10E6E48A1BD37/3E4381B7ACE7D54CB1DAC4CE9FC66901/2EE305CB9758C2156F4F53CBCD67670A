using FiorelloMVCProject.Data;
using FiorelloMVCProject.Services.Interfaces;
using FiorelloMVCProject.ViewsModel.Product;
using Microsoft.EntityFrameworkCore;

namespace FiorelloMVCProject.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductVM>> GetAllAdminAsync()
        {
            var products = await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Category)
                .Select(p => new ProductVM
                {
                    Name = p.Name,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    CreatedDate = p.CreatedDate,
                    CategoryName = p.Category != null ? p.Category.Name : string.Empty,
                    Images = p.ProductImages.Select(i => new ProductImageVM
                    {
                        Image = i.Image,
                        IsMain = i.IsMain
                    }).ToList()
                })
                .ToListAsync();

            return products;
        }

        public async Task<IEnumerable<ProductUIVM>> GetAllAsync()
        {
            var products =await _context.Products.Include(m=>m.ProductImages).Select(p => new ProductUIVM
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryId = p.CategoryId,
                Image = p.ProductImages!.FirstOrDefault(m=>m.IsMain).Image
            }).ToListAsync();
            return products;
        }

        public async Task<ProductDetailVM?> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .Where(p => p.Id == id)
                .Select(p => new ProductDetailVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name,
                    Images = p.ProductImages.Select(i => new ProductImageVM
                    {
                        Image = i.Image,
                        IsMain = i.IsMain
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return product;
        }

    }
}
