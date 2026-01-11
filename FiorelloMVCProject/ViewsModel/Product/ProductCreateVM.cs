using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace FiorelloMVCProject.ViewsModel.Product
{
    public class ProductCreateVM
    {
        [Required]
        [MaxLength(60)]
        public string Name { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string Description { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public IFormFile[] Photos { get; set; }
    }
}
