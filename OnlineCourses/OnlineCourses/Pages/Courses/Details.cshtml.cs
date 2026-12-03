
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OnlineCourses.Pages.Courses
{
    public class DetailsModel : PageModel
    {
        // Назва курсу
        public string? CourseName { get; set; }

        // Отримання параметра з адресного рядка
        public void OnGet(string? name)
        {
            CourseName = name;
        }
    }
}
