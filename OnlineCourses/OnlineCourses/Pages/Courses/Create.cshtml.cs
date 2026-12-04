
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineCourses.Models;

namespace OnlineCourses.Pages.Courses
{
    public class CreateModel : PageModel
    {
        // Прив'язка даних форми до моделі
        [BindProperty]
        public Course Course { get; set; } = new();

        // Відкриття форми
        public void OnGet()
        {
            Course.StartDate = DateTime.Today;
            Course.IsAvailable = true;
        }

        // Обробка відправлення форми
        public IActionResult OnPost()
        {
            // Перевірка кількості годин
            if (Course.Hours <= 0)
            {
                ModelState.AddModelError(
                    "Course.Hours",
                    "Кількість годин повинна бути більшою за 0.");
            }

            // Перевірка назви курсу
            if (string.IsNullOrWhiteSpace(Course.Title))
            {
                ModelState.AddModelError(
                    "Course.Title",
                    "Введіть назву курсу.");
            }

            // Перевірка імені викладача
            if (string.IsNullOrWhiteSpace(Course.InstructorName))
            {
                ModelState.AddModelError(
                    "Course.InstructorName",
                    "Введіть ім'я викладача.");
            }

            // Перевірка вартості
            if (Course.Cost < 0)
            {
                ModelState.AddModelError(
                    "Course.Cost",
                    "Вартість не може бути від'ємною.");
            }

            // Повторне відображення форми при помилках
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Додавання курсу до сховища
            CourseStore.Add(Course);

            // Повідомлення про успішне додавання
            TempData["Message"] = "Курс успішно додано!";

            // Перенаправлення на сторінку списку (PRG)
            return RedirectToPage("./Index");
        }
    }
}
