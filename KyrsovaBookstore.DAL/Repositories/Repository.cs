using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using KyrsovaBookstore.DAL.Context;
using KyrsovaBookstore.DAL.Interfaces;

namespace KyrsovaBookstore.DAL.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly BookstoreDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(BookstoreDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public IEnumerable<T> GetAll() => _dbSet.ToList();

        public T? GetById(int id) => _dbSet.Find(id);

        public void Add(T entity) => _dbSet.Add(entity);

        public void Update(T entity) => _dbSet.Update(entity);

        public void Delete(T entity) => _dbSet.Remove(entity);
    }
}
