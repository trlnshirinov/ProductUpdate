using FiorelloMVCProject.Data;
using FiorelloMVCProject.Models;
using FiorelloMVCProject.Services.Interfaces;
using FiorelloMVCProject.ViewsModel.Blog;
using Microsoft.EntityFrameworkCore;

namespace FiorelloMVCProject.Services
{
    public class BlogService : IBlogService
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService; 

        public BlogService(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task CreateAsync(BlogCreateVM model)
        {
            List<BlogImage> images = [];
            foreach (var item in model.Photos)
            {
                var fileName = _fileService.GenerateUniqueFileName(item.FileName);
                var path = _fileService.GeneratePath("assets/img", fileName);
                await _fileService.UploadAsync(item, path);
                images.Add(new BlogImage
                {
                    Image = fileName
                });

            }
            images.FirstOrDefault().Ismain = true;
            Blog blog = new Blog
            {
                Title = model.Title,
                Description = model.Description,
                TeacherName = model.TeacherName,
                CreatedDate = DateTime.Now,
                Images = images
            };
            await _context.Blogs.AddAsync(blog);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<BlogVM>> GetAllAdminAsync()
        {
            IEnumerable<BlogVM> blogs = await _context.Blogs
                .Include(b => b.Images)
                .Select(b => new BlogVM
                {
                    Title = b.Title,
                    Description = b.Description,
                    TeacherName = b.TeacherName,
                    CreatedDate = b.CreatedDate,
                    BlogImage = b.Images
                        .Where(i => i.Ismain)
                        .Select(i => new BlogImageUIVM
                        {
                            Image = i.Image,
                            Ismain = i.Ismain
                        })
                        .FirstOrDefault()
                })
                .ToListAsync();
            
            return blogs;
        }

        public async Task<IEnumerable<BlogUIVM>> GetAllAsync()
        {
            var blogs = await _context.Blogs.Include(b => b.Images)
                .Select(m=> new BlogUIVM
                {
                    Id = m.Id,
                    Title = m.Title,
                    Description = m.Description,
                    Image = m.Images.FirstOrDefault(i => i.Ismain).Image,
                    CreatedDate = m.CreatedDate

                })
                .ToListAsync();
            return blogs;
        }

        public async Task<BlogDetailVM> GetBlogById(int? id)
        {
            var blog = await _context.Blogs.Include(b => b.Images)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (blog == null) return null;

            return new BlogDetailVM
            {
                Id = blog.Id,
                Title = blog.Title,
                Description = blog.Description,
                TeacherName = blog.TeacherName,
                CreatedDate = blog.CreatedDate,
                BlogImage = blog.Images
                    .Where(i => i.Ismain)
                    .Select(i => new BlogImageUIVM
                    {
                        Image = i.Image,
                        Ismain = i.Ismain
                    })
                    .FirstOrDefault()
            };
        }
    }
}
