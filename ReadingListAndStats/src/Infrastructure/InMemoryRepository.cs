using ReadingList.src.Domain;
using ReadingList.src.Domain.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReadingList.src.Infrastructure
{
    public class InMemoryRepository<T, Tkey> : IRepository<T, Tkey>
    {
        private ConcurrentDictionary<Tkey, T> _readingList = new();
        public Task<Result<T>> AddAsync(T entity)
        {
            throw new NotImplementedException();
        }

        public Task<Result<T>> DeleteAsync(Tkey id)
        {
            throw new NotImplementedException();
        }

        public Task<Result<List<T>>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Result<T>> GetByIdAsync(Tkey id)
        {
            throw new NotImplementedException();
        }

        public Task<Result<T>> UpdateAsync(T entity)
        {
            throw new NotImplementedException();
        }
    }
}
