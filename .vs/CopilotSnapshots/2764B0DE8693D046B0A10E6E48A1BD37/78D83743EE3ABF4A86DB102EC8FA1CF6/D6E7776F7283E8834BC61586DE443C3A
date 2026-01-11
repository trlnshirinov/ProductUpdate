using FiorelloMVCProject.Data;
using FiorelloMVCProject.Services.Interfaces;
using FiorelloMVCProject.ViewsModel.Product;
using Microsoft.EntityFrameworkCore;
using FiorelloMVCProject.Models;
using System.Collections.Generic;
using System.Linq;

namespace FiorelloMVCProject.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public ProductService(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task CreateAsync(ProductCreateVM model)
        {
            List<ProductImage> images = new List<ProductImage>();
            foreach (var item in model.Photos)
            {
                var fileName = _fileService.GenerateUniqueFileName(item.FileName);
                var path = _fileService.GeneratePath("assets/img", fileName);
                await _fileService.UploadAsync(item, path);

                images.Add(new ProductImage
                {
                    Image = fileName,
                });
            }

            if (images.Any())
                images.First().IsMain = true;

            Product product = new Product
            {
                Name = model.Name,
                Price = model.Price,
                CategoryId = model.CategoryId,
                Description = model.Description,
                ProductImages = images
            };

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, ProductUpdateVM model)
        {
            var product = await _context.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return;

            product.Name = model.Name;
            product.Price = model.Price;
            product.Description = model.Description;
            product.CategoryId = model.CategoryId;

            if (model.Photos != null && model.Photos.Length > 0)
            {
                foreach (var file in model.Photos)
                {
                    var fileName = _fileService.GenerateUniqueFileName(file.FileName);
                    var path = _fileService.GeneratePath("assets/img", fileName);
                    await _fileService.UploadAsync(file, path);

                    product.ProductImages.Add(new ProductImage
                    {
                        Image = fileName,
                    });
                }

                // if there was no main image, set first uploaded as main
                if (!product.ProductImages.Any(pi => pi.IsMain) && product.ProductImages.Any())
                {
                    product.ProductImages.First().IsMain = true;
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task SetMainImageAsync(int productId, int imageId)
        {
            var product = await _context.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.Id == productId);
            if (product == null) return;

            var img = product.ProductImages.FirstOrDefault(i => i.Id == imageId);
            if (img == null) return;

            foreach (var i in product.ProductImages)
                i.IsMain = false;

            img.IsMain = true;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteImageAsync(int productId, int imageId)
        {
            var image = await _context.ProductImages.FirstOrDefaultAsync(pi => pi.Id == imageId && pi.ProductId == productId);
            if (image == null) return;
            if (image.IsMain) return; // do not delete main

            string path = _file_service_generatepath_fallback(image.Image);
            _fileService.Delete(path);

            _context.ProductImages.Remove(image);
            await _context.SaveChangesAsync();
        }

        // fallback wrapper for file path generation
        private string _file_service_generatepath_fallback(string fileName)
        {
            return _fileService.GeneratePath("assets/img", fileName);
        }

        public async Task<IEnumerable<ProductVM>> GetAllAdminAsync()
        {
            var products = await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Category)
                .Select(p => new ProductVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    CreatedDate = p.CreatedDate,
                    CategoryName = p.Category != null ? p.Category.Name : string.Empty,
                    Images = p.ProductImages.Select(i => new ProductImageVM
                    {
                        Id = i.Id,
                        Image = i.Image,
                        IsMain = i.IsMain
                    }).ToList()
                })
                .ToListAsync();

            return products;
        }

        public async Task<IEnumerable<ProductUIVM>> GetAllAsync()
        {
            var products = await _context.Products.Include(m => m.ProductImages).Select(p => new ProductUIVM
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryId = p.CategoryId,
                Image = p.ProductImages!.FirstOrDefault(m => m.IsMain).Image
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
                        Id = i.Id,
                        Image = i.Image,
                        IsMain = i.IsMain
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return product;
        }

    }
}
