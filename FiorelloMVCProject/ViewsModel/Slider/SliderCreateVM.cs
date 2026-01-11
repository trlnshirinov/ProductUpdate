using System.ComponentModel.DataAnnotations;

namespace FiorelloMVCProject.ViewsModel.Slider
{
    public class SliderCreateVM
    {
        [Required]
        public IFormFile Image { get; set; }
    }
}
