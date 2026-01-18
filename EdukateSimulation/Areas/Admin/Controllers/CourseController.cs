using EdukateSimulation.Contexts;
using EdukateSimulation.Models;
using EdukateSimulation.ViewModels.CourseViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EdukateSimulation.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CourseController(AppDbContext _context,IWebHostEnvironment _environment) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var courses = await _context.Courses.Select(course => new CourseGetVM()
            {
               Id= course.Id,
               Name=course.Name,
               Rating= course.Rating,
               TeacherFullName=course.Teacher.FullName,
               ImagePath=course.ImagePath
            }).ToListAsync();
            return View(courses);
        }
        public async Task<IActionResult> Create()
        {
            await SendTeachersWithViewBag();
            return View();
        }

        private async Task SendTeachersWithViewBag()
        {
            var teachers = await _context.Teachers.ToListAsync();
            ViewBag.Teachers = teachers;
        }


        [HttpPost]
        public async Task<IActionResult> Create(CourseCreateVM vm)
        {
            await SendTeachersWithViewBag();
            if (!ModelState.IsValid)
                return View(vm);

            var isExistTeacher = await _context.Teachers.AnyAsync(x => x.Id == vm.TeacherId);

            if(!isExistTeacher){
                ModelState.AddModelError("TeacherId", "This Teacher is not found");
                return View(vm);
            }

            if (vm.Image.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("Image", "Image max size must be 2 mb");
                return View(vm);
            }
            if (!vm.Image.ContentType.Contains("image"))
            {
                ModelState.AddModelError("Image","You can only upload file with image type");
                return View(vm);

            }
            string uniqueFileName = Guid.NewGuid().ToString() + vm.Image.FileName;
            string folderPath = Path.Combine(_environment.WebRootPath, "assets", "images");
           string path =Path.Combine(folderPath, uniqueFileName);

            using FileStream stream = new(path, FileMode.Create);
            await vm.Image.CopyToAsync(stream);
            Course course = new()
            {
                Name = vm.Name,
                Rating = vm.Rating,
                TeacherId = vm.TeacherId,
                ImagePath=uniqueFileName
            };
             await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index)) ;


        }
    }
}
