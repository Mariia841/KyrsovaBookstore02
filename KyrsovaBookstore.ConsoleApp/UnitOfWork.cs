using KyrsovaBookstore.DAL.Context;
using KyrsovaBookstore.DAL.Entities;
using KyrsovaBookstore.DAL.Interfaces;
using KyrsovaBookstore.Entities;
using System;

namespace KyrsovaBookstore.DAL.Repositories
{
    public class UnitOfWork : IDisposable
    {
        private readonly BookstoreDbContext _context;

        public IRepository<Book> Books { get; }
        public IRepository<Author> Authors { get; }
        public IRepository<Publisher> Publishers { get; }
        public IRepository<Sale> Sales { get; }
        public IRepository<User> Users { get; }

        public UnitOfWork(BookstoreDbContext context)
        {
            _context = context;
            Books = new Repository<Book>(_context);
            Authors = new Repository<Author>(_context);
            Publishers = new Repository<Publisher>(_context);
            Sales = new Repository<Sale>(_context);
            Users = new Repository<User>(_context);
        }

        public int Complete() => _context.SaveChanges();

        public void Dispose() => _context.Dispose();
    }
}
