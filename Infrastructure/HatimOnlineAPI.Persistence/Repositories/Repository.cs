using HatimOnlineAPI.Application.Repositories;
using HatimOnlineAPI.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using HatimOnlineAPI.Domain.Entities;

namespace HatimOnlineAPI.Persistence.Repositories
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        private readonly HatimOnlineDbContext _context;
        public DbSet<TEntity> Table => _context.Set<TEntity>();
        
        public Repository(HatimOnlineDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AddAsync(TEntity entity)
        {
    
             var a = await Table.AddAsync(entity);
            if (a.State != EntityState.Added)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public async Task AddRangeAsync(IEnumerable<TEntity> entities)
        {
            await Table.AddRangeAsync(entities);
        }

        public IQueryable<TEntity> GetAll()
        {
            return Table.AsQueryable();
        }

        public async Task<TEntity> GetSingleAsync(Expression<Func<TEntity, bool>> expression)
        {
            var a = await Table.AsQueryable().SingleOrDefaultAsync(expression!);
            if (a!=null)
            {
                return a;
            }
            else
            {
                throw new Exception("Aranan kriterlere uygun veri bulunamadı");
            }

        }

        public IQueryable<TEntity> GetWhere(Expression<Func<TEntity, bool>> expression)
        {
            return Table.AsQueryable().Where(expression);
        }

        public String Remove(TEntity entity)
        {
            EntityEntry entityEntry = Table.Remove(entity);
            if (entityEntry.State != EntityState.Deleted)
            {
                throw new Exception("Silme işlemi başarısız");
            }
            else 
            {
                return "Silme işlemi başarılı";
            }

        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
