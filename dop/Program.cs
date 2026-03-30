using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book[] books = new Book[3];

            books[0] = new Book();

            books[1] = new Book("Евгений Онегин", "Александр Пушкин");

            books[2] = new Book("Человек паук", "Стен Ли", 1967, 2500.0);

            books[1].ApplyDiscount(15);  
            books[2].ApplyDiscount(45); 

            Console.WriteLine("Информация о книгах:");
            foreach (var book in books)
            {
                book.PrintInfo();
            }
            Console.WriteLine($"Общее количество созданных книг: {Book.GetTotalBooks()}");
        }
    }
    interface IDiscountable
    {
        void ApplyDiscount(double percent);
        double GetDiscountedPrice();
    }
    class Book
    {
        public string Title;
        public string Author;
        public int Year;
        public double Price;
        private double discountPercent = 0;
        private static int totalBooksCreated = 0;
        public Book()
        {
            Title = "Неизвестно";
            Author = "Неизвестен";
            Year = 2000;
            Price = 0.0;
            totalBooksCreated++;
        }
        public Book(string title, string author) : this(title, author, 2000, 0.0)
        {
            Title = title;
            Author = author;
        }
        public Book(string title, string author, int year, double price)
        {
            Title = title;
            Author = author;
            Year = year;
            Price = price;
            totalBooksCreated++;
        }
        public void ApplyDiscount(double percent)
        {
            if (percent > 50)
                discountPercent = 50;
            else if (percent < 0)
                discountPercent = 0;
            else
                discountPercent = percent;
        }

        public double GetDiscountedPrice()
        {
            return Price * (1 - discountPercent / 100);
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Название: {Title}");
            Console.WriteLine($"Автор: {Author}");
            Console.WriteLine($"Год издания: {Year}");
            Console.WriteLine($"Исходная цена: {Price:F2} руб.");
            Console.WriteLine($"Цена со скидкой: {GetDiscountedPrice():F2} руб.");
            Console.WriteLine(new string('-', 40));
        }
        public static int GetTotalBooks()
        {
            return totalBooksCreated;
        }
    }
}
