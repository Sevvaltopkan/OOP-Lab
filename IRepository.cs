using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example
{
    public interface IRepository <T> where T : BaseClass
    {
        T GetById(Guid id);
        List<T> GetAll();
        void Add(T entity);
        void Delete(Guid id);
        void Update(T entity);
    }
}
