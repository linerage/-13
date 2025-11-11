using System;
using System.Collections.Generic;
using System.Linq;

namespace LibrarySystem
{
    public abstract class LibraryItem
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public bool IsAvailable { get; set; }
        protected LibraryItem(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
            IsAvailable = true;
        }
        public virtual string GetInfo()
        {
            return $"{Title} - {Author} ({Year}) [{(IsAvailable ? "Доступен" : "Выдан")}]";
        }
        public void CheckOut() => IsAvailable = false;
        public void Return() => IsAvailable = true;
    }
    public class Book : LibraryItem
    {
        public int PageCount { get; set; }
        public string ISBN { get; set; }

        public Book(string title, string author, int year, int pageCount, string isbn)
            : base(title, author, year)
        {
            PageCount = pageCount;
            ISBN = isbn;
        }
        public override string GetInfo() => $"{base.GetInfo()}, {PageCount} стр., ISBN: {ISBN}";

        public class Magazine : LibraryItem
        {
            public int IssueNumber { get; set; }

            public Magazine(string title, string author, int year, int issueNumber)
                : base(title, author, year)
            {
                IssueNumber = issueNumber;
            }

            public override string GetInfo() => $"{base.GetInfo()}, Выпуск: {IssueNumber}";
        }
        public class DVD : LibraryItem
        {
            public int Duration { get; set; }

            public DVD(string title, string author, int year, int duration)
                : base(title, author, year)
            {
                Duration = duration;
            }
            public override string GetInfo() => $"{base.GetInfo()}, {Duration} мин.";
        }
        public class Audiobook : LibraryItem
        {
            public int Duration { get; set; }
            public string Narrator { get; set; }

            public Audiobook(string title, string author, int year, int duration, string narrator)
                : base(title, author, year)
            {
                Duration = duration;
                Narrator = narrator;
            }
            public override string GetInfo() => $"{base.GetInfo()}, {Duration} мин., Диктор: {Narrator}";
        }
        public class Library
        {
            private List<LibraryItem> items = new List<LibraryItem>();

            public void AddItem(LibraryItem item) => items.Add(item);

            public List<LibraryItem> Search(string query) =>
                items.Where(item =>
                    item.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    item.Author.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();

            public List<LibraryItem> GetAvailable() =>
                items.Where(item => item.IsAvailable).ToList();

            public void DisplayAll()
            {
                foreach (var item in items)
                    Console.WriteLine(item.GetInfo());
            }
        }
        class Program
        {
            static void Main()
            {
                Library library = new Library();
                library.AddItem(new Book("Война и мир", "Лев Толстой", 1869, 1225, "978-5-389-00001-1"));
                library.AddItem(new Magazine("National Geographic", "NG Society", 2023, 245));
                library.AddItem(new DVD("Крестный отец", "Фрэнсис Коппола", 1972, 175));
                library.AddItem(new Audiobook("Гарри Поттер", "Джоан Роулинг", 1997, 540, "Стивен Фрай"));
                library.Search("Война и мир").First().CheckOut();

                Console.WriteLine(" Все материалы ");
                library.DisplayAll();

                Console.WriteLine("\n Доступные материалы ");
                foreach (var item in library.GetAvailable())
                    Console.WriteLine(item.GetInfo());

                Console.WriteLine("\n Поиск по автору ");
                foreach (var item in library.Search("толстой"))
                    Console.WriteLine(item.GetInfo());
            }
        }
    }
}