using System.ComponentModel.DataAnnotations;

namespace FiorelloMVCProject.ViewsModel.Blog
{
    public class BlogCreateVM
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string TeacherName { get; set; }
        [Required]
        public List<IFormFile> Photos { get; set; }
    }
}
