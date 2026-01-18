using EdukateSimulation.Models.Common;

namespace EdukateSimulation.Models
{
    public class Course : BaseEntity
    {
        public string Name { get; set; }= string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public double Rating { get; set; }
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;
        
    }
  
}
