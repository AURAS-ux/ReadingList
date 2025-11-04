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
    public class InMemoryRepository<Tkey, T> : IRepository<Tkey, T>
    {
        private ConcurrentDictionary<Tkey, T> _readingList = new();
        public Result<T> Add(Tkey key, T entity)
        {
            if (!_readingList.TryAdd(key, entity))
            {
                return Result<T>.Fail("Entity with the same key already exists.");
            }
            return Result<T>.Ok(entity);
        }

        public async Task<Result<List<T>>> AddMultipleAsync(Tkey[] keys, T[] entities)
        {
            if(keys == null || entities == null)
            {
                return Result<List<T>>.Fail("Keys or entities cannot be empty or null.");
            }

            if (keys.Length != entities.Length)
            {
                return Result<List<T>>.Fail("Keys and entities count do not match.");
            }
            List<Task<Result<T>>> tasks = keys.Select((key, index) => Task.Run(() => Add(key, entities[index]))).ToList();
            Result<T>[] results;
            try
            {
                results = await Task.WhenAll(tasks);
            }
            catch(Exception ex)
            {
                return Result<List<T>>.Fail($"An error occurred while adding entities: {ex.Message}");
            }

            var failures = results.Where(r => !r.IsSuccess).ToList();
            if (failures.Count > 0)
            {
                string combinedErrors = string.Join("; ", failures.Select(f => f.Error));
                return Result<List<T>>.Fail(combinedErrors);
            }
            
            var addedEntities = results.Where(result => result.IsSuccess)
                                        .Select(result => result.Value!)
                                        .ToList();
            return Result<List<T>>.Ok(addedEntities);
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
