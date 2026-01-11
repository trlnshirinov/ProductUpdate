using System.ComponentModel.DataAnnotations;

namespace FiorelloMVCProject.ViewsModel.Slider
{
    public class SliderUpdateVM
    {
        public int Id { get; set; }
        public string? Image { get; set; }
        [Required]
        public IFormFile? NewImage { get; set; }
    }
}
