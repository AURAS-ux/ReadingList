using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadingList.src.Domain.Interfaces
{
    public interface IRepository<Tkey, T>
    {
        public Task<Result<T>> GetByIdAsync(Tkey id);
        public Task<Result<List<T>>> GetAllAsync();
        public Result<T> Add(Tkey key,T entity);
        public Task<Result<List<T>>> AddMultipleAsync(Tkey[] keys, T[] entities);
        public Task<Result<T>> UpdateAsync(T entity);
        public Task<Result<T>> DeleteAsync(Tkey id);
    }
}
