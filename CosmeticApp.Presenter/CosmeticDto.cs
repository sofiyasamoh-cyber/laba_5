using System.ComponentModel;
using System.Runtime.CompilerServices;
using CosmeticApp.Model;

namespace CosmeticApp.Presenter.ViewModels
{
    /// <summary>
    /// ViewModel для отображения и редактирования данных о косметическом продукте.
    /// Реализует INotifyPropertyChanged для поддержки двусторонней привязки данных в UI.
    /// </summary>
    public class CosmeticDto : INotifyPropertyChanged
    {
        private int _id;
        private string _name;
        private Brand _brand;
        private Category _category;
        private decimal _price;
        private int _expiryInMonths;

        /// <summary>
        /// Уникальный идентификатор косметического продукта
        /// </summary>
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Название косметического продукта
        /// </summary>
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Бренд косметического продукта
        /// </summary>
        public Brand Brand
        {
            get => _brand;
            set { _brand = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Категория косметического продукта
        /// </summary>
        public Category Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Цена продукта в валюте
        /// </summary>
        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Срок годности в месяцах
        /// </summary>
        public int ExpiryInMonths
        {
            get => _expiryInMonths;
            set { _expiryInMonths = value; OnPropertyChanged(); }
        }

        /// <summary>
        /// Событие, возникающее при изменении значения свойства
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Вызывает событие PropertyChanged для указанного свойства.
        /// Используется для уведомления UI об изменениях в данных.
        /// </summary>
        /// <param name="propertyName">Имя измененного свойства. Если не указано, используется имя вызывающего свойства.</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Создает CosmeticDto из доменного объекта Cosmetic.
        /// Используется для преобразования данных из слоя модели в слой представления.
        /// </summary>
        /// <param name="domain">Доменный объект Cosmetic</param>
        /// <returns>ViewModel объект CosmeticDto или null если передан null</returns>
        public static CosmeticDto FromDomain(Cosmetic domain)
        {
            if (domain == null) return null;

            return new CosmeticDto
            {
                Id = domain.Id,
                Name = domain.Name,
                Brand = domain.Brand,
                Category = domain.Category,
                Price = domain.Price,
                ExpiryInMonths = domain.ExpiryInMonths
            };
        }

        /// <summary>
        /// Преобразует CosmeticDto обратно в доменный объект Cosmetic.
        /// Используется для сохранения изменений из UI в слой модели.
        /// </summary>
        /// <returns>Доменный объект Cosmetic с данными из ViewModel</returns>
        public Cosmetic ToDomain()
        {
            return new Cosmetic(Name, Brand, Category, Price, ExpiryInMonths)
            {
                Id = Id
            };
        }
    }
}