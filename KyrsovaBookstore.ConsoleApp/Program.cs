
using KyrsovaBookstore.DAL.Context;
using KyrsovaBookstore.DAL.Repositories;
using KyrsovaBookstore.DAL.Entities;
using System;


namespace KyrsovaBookstore.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            using var context = new BookstoreDbContext();
            var unitOfWork = new UnitOfWork(context);

            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== Книжковий магазин ===");
                Console.WriteLine("1. Додати автора");
                Console.WriteLine("2. Переглянути авторів");
                Console.WriteLine("3. Додати книгу");
                Console.WriteLine("4. Переглянути книги");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddAuthor(unitOfWork);
                        break;
                    case "2":
                        ViewAuthors(unitOfWork);
                        break;
                    case "3":
                        AddBook(unitOfWork);
                        break;
                    case "4":
                        ViewBooks(unitOfWork);
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Невірний вибір. Натисніть Enter...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void AddAuthor(UnitOfWork unitOfWork)
        {
            Console.Write("Ім'я: ");
            var name = Console.ReadLine();
            Console.Write("Прізвище: ");
            var surname = Console.ReadLine();
            Console.Write("По-батькові (необов'язково): ");
            var lastname = Console.ReadLine();
            Console.Write("Дата народження (yyyy-mm-dd): ");
            var birthday = DateTime.Parse(Console.ReadLine());

            var author = new Author
            {
                Name = name!,
                Surname = surname!,
                Lastname = string.IsNullOrWhiteSpace(lastname) ? null : lastname,
                Birthday = birthday
            };

            unitOfWork.Authors.Add(author);
            unitOfWork.Complete();

            Console.WriteLine("Автор доданий. Натисніть Enter...");
            Console.ReadLine();
        }

        static void ViewAuthors(UnitOfWork unitOfWork)
        {
            var authors = unitOfWork.Authors.GetAll();
            Console.WriteLine("=== Список авторів ===");
            foreach (var author in authors)
            {
                Console.WriteLine($"{author.Id}: {author.Name} {author.Surname} ({author.Birthday:yyyy-MM-dd})");
            }
            Console.WriteLine("Натисніть Enter...");
            Console.ReadLine();
        }

        static void AddBook(UnitOfWork unitOfWork)
        {
            Console.Write("Назва книги: ");
            var title = Console.ReadLine();
            Console.Write("Жанр: ");
            var genre = Console.ReadLine();
            Console.Write("Кількість сторінок: ");
            var pageCount = int.Parse(Console.ReadLine()!);
            Console.Write("Рік видання: ");
            var year = int.Parse(Console.ReadLine()!);
            Console.Write("Собівартість: ");
            var costPrice = decimal.Parse(Console.ReadLine()!);
            Console.Write("Ціна продажу: ");
            var salePrice = decimal.Parse(Console.ReadLine()!);

            Console.Write("ID автора: ");
            var authorId = int.Parse(Console.ReadLine()!);
            Console.Write("ID видавця: ");
            var publisherId = int.Parse(Console.ReadLine()!);

            var book = new Book
            {
                Title = title!,
                Genre = genre!,
                PageCount = pageCount,
                Year = year,
                CostPrice = costPrice,
                SalePrice = salePrice,
                AuthorId = authorId,
                PublisherId = publisherId
            };

            unitOfWork.Books.Add(book);
            unitOfWork.Complete();

            Console.WriteLine("Книга додана. Натисніть Enter...");
            Console.ReadLine();
        }

        static void ViewBooks(UnitOfWork unitOfWork)
        {
            var books = unitOfWork.Books.GetAll();
            Console.WriteLine("=== Список книг ===");
            foreach (var book in books)
            {
                Console.WriteLine($"{book.Id}: {book.Title} ({book.Year}) - {book.Genre}, {book.PageCount} стор., Ціна: {book.SalePrice:C}");
            }
            Console.WriteLine("Натисніть Enter...");
            Console.ReadLine();
        }
    }
}
