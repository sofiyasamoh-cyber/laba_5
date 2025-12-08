using System.Collections.Generic;
using System.Data.Entity;
using CosmeticApp.DataAccessLayer;
using CosmeticApp.Model;

namespace CosmeticApp.DataAccessLayer
{
    /// <summary>
    /// Контекст базы данных Entity Framework для работы с косметическими продуктами
    /// </summary>
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Инициализирует новый экземпляр контекста базы данных
        /// Использует строку подключения "CosmeticDb" из конфигурации
        /// </summary>
        public AppDbContext() : base("name=CosmeticDb") { }

        /// <summary>
        /// Набор данных для работы с косметическими продуктами
        /// </summary>
        public DbSet<Cosmetic> Cosmetics { get; set; }
    }
}
