using System.ComponentModel.DataAnnotations;

namespace FiorelloMVCProject.ViewsModel.Category
{
    public class CategoryUpdateVM
    {
        [Required(ErrorMessage ="Category can't be empty.")]
        [MaxLength(20,ErrorMessage ="Category name can't be more than 20 characters.")]
        public string Name { get; set; }
    }
}
