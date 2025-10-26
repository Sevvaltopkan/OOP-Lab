using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example
{
    public class InMemoryRepository<T> : IRepository<T> where T : BaseClass
    {
        private static readonly List<T> _items = new List<T>();
        public void Add(T entity)
        {
            _items.Add(entity);
        }

        public void Delete(Guid id)
        {
            var existing = GetById(id);
            if (existing != null)
            {
                _items.Remove(existing);
            }
        }

        public List<T> GetAll()
        {
            return new List<T>(_items);
        }

        public T GetById(Guid id)
        {
            return _items.FirstOrDefault(x => x.Id == id);
        }

        public void Update(T entity)
        {
            var existing = GetById(entity.Id);
            if (existing != null)
            {
                _items.Remove(existing);
                _items.Add(entity);
            }
        }
    }
}
