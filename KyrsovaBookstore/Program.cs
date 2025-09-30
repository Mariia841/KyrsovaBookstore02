namespace KyrsovaBookstore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new BookstoreDbContext();
            var unitOfWork = new UnitOfWork(context);

            var author = new DAL.Entities.Author
            {
                Name = "George",
                Surname = "Orwell",
                Birthday = new DateTime(1903, 6, 25)
            };

            await unitOfWork.Authors.AddAsync(author);
            await unitOfWork.CompleteAsync();

            Console.WriteLine("Автор доданий!");
        }
    }
}
