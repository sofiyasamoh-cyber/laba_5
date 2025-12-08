using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CosmeticApp.DataAccessLayer;
using CosmeticApp.Model;

namespace CosmeticApp.DataAccessLayer
{
    /// <summary>
    /// Реализация репозитория для работы с базой данных с использованием Entity Framework
    /// </summary>
    /// <typeparam name="T">Тип доменного объекта, должен реализовывать IDomainObject</typeparam>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        private readonly AppDbContext _context = new AppDbContext();

        /// <summary>
        /// Добавляет новую сущность в базу данных
        /// </summary>
        /// <param name="entity">Добавляемая сущность</param>
        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
            _context.SaveChanges();
        }

        /// <summary>
        /// Удаляет сущность из базы данных по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор удаляемой сущности</param>
        public void Delete(int id)
        {
            var entity = _context.Set<T>().Find(id);
            if (entity != null)
            {
                _context.Set<T>().Remove(entity);
                _context.SaveChanges();
            }
        }

        /// <summary>
        /// Получает все сущности из базы данных
        /// </summary>
        /// <returns>Коллекция всех сущностей</returns>
        public IEnumerable<T> ReadAll()
        {
            return _context.Set<T>().ToList();
        }

        /// <summary>
        /// Получает сущность из базы данных по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор искомой сущности</param>
        /// <returns>Найденная сущность или null, если сущность не найдена</returns>
        public T ReadById(int id)
        {
            return _context.Set<T>().Find(id);
        }

        /// <summary>
        /// Обновляет существующую сущность в базе данных
        /// </summary>
        /// <param name="entity">Обновляемая сущность с новыми данными</param>
        public void Update(T entity)
        {
            var existing = _context.Set<T>().Find(entity.Id);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(entity);
                _context.SaveChanges();
            }
        }
    }
}
