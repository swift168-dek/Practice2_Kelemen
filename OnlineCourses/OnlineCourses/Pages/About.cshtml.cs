
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OnlineCourses.Pages
{
    public class AboutModel : PageModel
    {
        // Властивість для збереження дати та часу
        public string CurrentDateTime { get; set; } = "";

        // Метод виконується при відкритті сторінки
        public void OnGet()
        {
            CurrentDateTime = DateTime.Now
                .ToString("dd.MM.yyyy HH:mm:ss");
        }
    }
}
