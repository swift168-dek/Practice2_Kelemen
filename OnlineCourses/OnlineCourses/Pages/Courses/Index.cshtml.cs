
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineCourses.Models;

namespace OnlineCourses.Pages.Courses
{
    public class IndexModel : PageModel
    {
        // Список курсів
        public List<Course> Courses { get; set; } = new();

        // Тип відображення
        public string ViewMode { get; set; } = "table";

        // Отримання курсів зі сховища
        public void OnGet(string? view)
        {
            ViewMode = view == "cards" ? "cards" : "table";

            Courses = CourseStore.GetAll();
        }

        // Видалення курсу
        public IActionResult OnPostDelete(int id, string? view)
        {
            if (CourseStore.Remove(id))
            {
                TempData["Message"] = "Курс успішно видалено!";
            }
            else
            {
                TempData["Message"] = "Курс не знайдено!";
            }

            return RedirectToPage(new { view = view });
        }
    }
}
