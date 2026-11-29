using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Models;
using System.Linq.Expressions;

namespace SoruCevapPortali.Repositories
{
    public class GenericRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public List<T> GetList()
        {
            return _dbSet.OrderByDescending(x => x.Id).ToList();
        }

        public T? GetById(int id)
        {
            return _dbSet.FirstOrDefault(x => x.Id == id);
        }

        public List<T> Where(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.Where(predicate).ToList();
        }

        public void Add(T entity)
        {
            entity.CreatedDate = DateTime.Now;
            _dbSet.Add(entity);
            _context.SaveChanges();
        }

        public void Update(T entity)
        {
            entity.UpdatedDate = DateTime.Now;
            _dbSet.Update(entity);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = GetById(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                _context.SaveChanges();
            }
        }

        public int Count()
        {
            return _dbSet.Count();
        }
    }
}
