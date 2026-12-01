using ECommerce.Domain.Entities.Common;
using System.Linq.Expressions;

namespace ECommerce.Domain.Contracts;

public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey> where TKey : notnull
{
    Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default, params Expression<Func<TEntity, object>>[] includes);
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default, params Expression<Func<TEntity, object>>[] includes);
    void Add(TEntity entity);
    void Update(TEntity entity);
    void Remove(TEntity entity);
}
