
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineCourses.Models
{
    public static class CourseStore
    {
        // Список курсів у пам'яті
        private static readonly List<Course> courses = new()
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

        // Наступний ідентифікатор
        private static int nextId = 9;

        // Отримання всіх курсів
        public static List<Course> GetAll()
        {
            return courses.ToList();
        }

        // Пошук курсу за ідентифікатором
        public static Course? Find(int id)
        {
            return courses.FirstOrDefault(c => c.Id == id);
        }

        // Додавання нового курсу
        public static void Add(Course course)
        {
            course.Id = nextId++;
            courses.Add(course);
        }

        // Видалення курсу
        public static bool Remove(int id)
        {
            var course = Find(id);

            if (course == null)
            {
                return false;
            }

            return courses.Remove(course);
        }
    }
}
