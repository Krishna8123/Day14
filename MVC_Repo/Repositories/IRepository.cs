using System.Collections.Generic;

namespace MVC_Repo.Repositories
{
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> GetAll();
        T? Get(int id);
        void Add(T entity);
        void Update(T entity);
        void Remove(T entity);
        void Save();
    }
}
