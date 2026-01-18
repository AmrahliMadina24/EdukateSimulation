namespace EdukateSimulation.ViewModels.CourseViewModels
{
    public class CourseGetVM
    {
        public int Id { get; set; }
        public string Name { get; set; }= string.Empty;
        public double Rating { get; set; }
        public string ImagePath { get; set; }= string.Empty;
        public string TeacherFullName {  get; set; } = string.Empty;


    }
}
