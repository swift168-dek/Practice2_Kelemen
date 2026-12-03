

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

        public void OnGet(string? view)
        {
            ViewMode = view == "cards" ? "cards" : "table";

            // Заповнення списку курсів
            Courses = new List<Course>
            {
                new Course
                {
                    Id = 1,
                    Title = "Програмування C#",
                    InstructorName = "Олександр Коваль",
                    StartDate = new DateTime(2026, 12, 10),
                    Hours = 60,
                    Cost = 3000,
                    IsAvailable = true
                },

                new Course
                {
                    Id = 2,
                    Title = "Вебдизайн",
                    InstructorName = "Анна Бондар",
                    StartDate = new DateTime(2026, 12, 12),
                    Hours = 40,
                    Cost = 2500,
                    IsAvailable = true
                },

                new Course
                {
                    Id = 3,
                    Title = "HTML та CSS",
                    InstructorName = "Іван Шевченко",
                    StartDate = new DateTime(2026, 12, 15),
                    Hours = 24,
                    Cost = 0,
                    IsAvailable = true
                },

                new Course
                {
                    Id = 4,
                    Title = "JavaScript",
                    InstructorName = "Олег Мельник",
                    StartDate = new DateTime(2026, 12, 18),
                    Hours = 48,
                    Cost = 3200,
                    IsAvailable = true
                },

                new Course
                {
                    Id = 5,
                    Title = "Англійська мова",
                    InstructorName = "Марія Ткаченко",
                    StartDate = new DateTime(2026, 12, 20),
                    Hours = 64,
                    Cost = 4000,
                    IsAvailable = true
                },

                new Course
                {
                    Id = 6,
                    Title = "Основи SQL",
                    InstructorName = "Андрій Бойко",
                    StartDate = new DateTime(2026, 12, 22),
                    Hours = 30,
                    Cost = 0,
                    IsAvailable = true
                },

                new Course
                {
                    Id = 7,
                    Title = "Python",
                    InstructorName = "Олександр Коваль",
                    StartDate = new DateTime(2027, 1, 10),
                    Hours = 50,
                    Cost = 3500,
                    IsAvailable = false
                },

                new Course
                {
                    Id = 8,
                    Title = "Основи Figma",
                    InstructorName = "Анна Бондар",
                    StartDate = new DateTime(2027, 1, 15),
                    Hours = 20,
                    Cost = 0,
                    IsAvailable = true
                }

            };
            
        }
    }
}
