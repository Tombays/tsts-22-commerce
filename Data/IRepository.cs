using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace tsts_22_commerce.Data
{
    /// <summary>
    /// Интерфейс репозитория — принцип ISP (Interface Segregation) и DIP (Dependency Inversion).
    /// </summary>
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> GetAll();
        T GetById(int id);
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        void Save();
    }
}
