using System;
using System.Collections.Generic;
using System.Linq;

namespace EducationPlatform
{
    public abstract class Course
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public decimal Price { get; set; }

        public Course(string title, string author, decimal price)
        {
            Title = title;
            Author = author;
            Price = price;
        }
        public virtual string GetInfo() => $"{Title} - {Author} | {Price:C}";
        public abstract string GetCourseType();
    }
    public class VideoCourse : Course
    {
        public int VideoCount { get; set; }
        public int Duration { get; set; }

        public VideoCourse(string title, string author, decimal price, int videoCount, int duration)
            : base(title, author, price)
        {
            VideoCount = videoCount;
            Duration = duration;
        }
        public override string GetInfo() => $"{base.GetInfo()} | {VideoCount} видео, {Duration} мин.";
        public override string GetCourseType() => "Видеокурс";
    }
    public class TextCourse : Course
    {
        public int Chapters { get; set; }
        public int Pages { get; set; }

        public TextCourse(string title, string author, decimal price, int chapters, int pages)
            : base(title, author, price)
        {
            Chapters = chapters;
            Pages = pages;
        }
        public override string GetInfo() => $"{base.GetInfo()} | {Chapters} глав, {Pages} стр.";
        public override string GetCourseType() => "Текстовый курс";
    }
    public class InteractiveCourse : Course
    {
        public int Exercises { get; set; }
        public string CheckSystem { get; set; }

        public InteractiveCourse(string title, string author, decimal price, int exercises, string checkSystem)
            : base(title, author, price)
        {
            Exercises = exercises;
            CheckSystem = checkSystem;
        }

        public override string GetInfo() => $"{base.GetInfo()} | {Exercises} упр., система: {CheckSystem}";
        public override string GetCourseType() => "Интерактивный курс";
    }
    public class Platform
    {
        private List<Course> courses = new List<Course>();

        public void AddCourse(Course course) => courses.Add(course);

        public void ShowAll()
        {
            foreach (var course in courses)
                Console.WriteLine($"{course.GetCourseType()}: {course.GetInfo()}");
        }
        public List<Course> Find(string query) =>
            courses.Where(c => c.Title.Contains(query) || c.Author.Contains(query)).ToList();
    }
    class Program
    {
        static void Main()
        {
            Platform platform = new Platform();

            platform.AddCourse(new VideoCourse("C# для начинающих", "Ольга Веленко", 4900, 45, 720));
            platform.AddCourse(new TextCourse("Алгоритмы", "Николай Китч", 3200, 12, 350));
            platform.AddCourse(new InteractiveCourse("Веб-разработка", "Максим Орлов", 8900, 25, "Online Judge"));

            Console.WriteLine("Все курсы:   ");
            platform.ShowAll();

            Console.WriteLine("\nПоиск:      C# ");
            foreach (var course in platform.Find("C#"))
                Console.WriteLine(course.GetInfo());
        }
    }
}