using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace HatimOnlineAPI.Application.Repositories
{
    public interface IRepository<TEntity> where TEntity : class
    {
        IQueryable<TEntity> GetAll();
        IQueryable<TEntity> GetWhere(Expression<Func<TEntity,bool>> expression);
        Task<TEntity> GetSingleAsync(Expression<Func<TEntity,bool>> expression);
        Task<bool> AddAsync(TEntity entity);
        Task AddRangeAsync(IEnumerable<TEntity> entities);
        String Remove(TEntity entity);
        Task<int> SaveChangesAsync();

    }
}
