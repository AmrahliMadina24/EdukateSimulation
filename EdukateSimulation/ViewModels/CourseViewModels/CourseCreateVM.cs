using System.ComponentModel.DataAnnotations;

namespace EdukateSimulation.ViewModels.CourseViewModels
{
    public class CourseCreateVM
    {
        [Required,MaxLength(256),MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [Required,Range(0,5)]
        public double Rating { get; set; }
        [Required]
        public int TeacherId { get; set; }
        [Required]
        public IFormFile Image { get; set; } = null!;
    }
}
