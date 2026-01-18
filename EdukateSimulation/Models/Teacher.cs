using EdukateSimulation.Models.Common;

namespace EdukateSimulation.Models
{
    public class Teacher : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public ICollection<Course> Courses = [];
    }
}
