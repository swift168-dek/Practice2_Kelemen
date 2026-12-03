
namespace OnlineCourses.Models
{
    public class Course
    {
        // Унікальний ідентифікатор курсу
        public int Id { get; set; }

        // Назва курсу
        public string Title { get; set; } = "";

        // Ім'я викладача
        public string InstructorName { get; set; } = "";

        // Дата початку курсу
        public DateTime StartDate { get; set; }

        // Кількість навчальних годин
        public int Hours { get; set; }

        // Вартість курсу
        public decimal Cost { get; set; }

        // Чи відкрито запис на курс
        public bool IsAvailable { get; set; }
    }
}
