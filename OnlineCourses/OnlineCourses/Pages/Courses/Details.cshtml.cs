
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineCourses.Models;

namespace OnlineCourses.Pages.Courses
{
    public class DetailsModel : PageModel
    {
        // Обраний курс
        public Course Course { get; set; } = null!;

        public IActionResult OnGet(int id)
        {
            // Пошук курсу за ідентифікатором
            var course = CourseStore.Find(id);

            // Якщо курс не знайдено, повертаємо 404
            if (course == null)
            {
                return NotFound();
            }

            Course = course;

            return Page();
        }
    }
}
