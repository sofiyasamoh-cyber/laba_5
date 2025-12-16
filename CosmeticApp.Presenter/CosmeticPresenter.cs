using System;
using System.Linq;
using CosmeticApp.Logic;
using CosmeticApp.Model;
using CosmeticApp.Shared;

namespace CosmeticApp.Presenter
{
    public class CosmeticPresenter
    {
        private readonly ICosmeticView _view;
        private readonly ICosmeticLogic _logic;

        /// <summary>
        /// Инициализирует новый экземпляр класса CosmeticPresenter.
        /// </summary>
        /// <param name="view">Реализация интерфейса ICosmeticView, представляющая пользовательский интерфейс.</param>
        /// <param name="logic">Реализация интерфейса ICosmeticLogic, содержащая бизнес-логику приложения.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если view или logic равны null.</exception>
        public CosmeticPresenter(ICosmeticView view, ICosmeticLogic logic)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _logic = logic ?? throw new ArgumentNullException(nameof(logic));

            SubscribeToViewEvents();
            InitializeData();
        }

        /// <summary>
        /// Подписывается на все события, предоставляемые View.
        /// Позволяет презентеру реагировать на действия пользователя.
        /// </summary>
        private void SubscribeToViewEvents()
        {
            _view.LoadRequested += OnLoadRequested;
            _view.CosmeticSelected += OnCosmeticSelected;
            _view.CosmeticCreateRequested += OnCosmeticCreateRequested;
            _view.CosmeticUpdateRequested += OnCosmeticUpdateRequested;
            _view.CosmeticDeleteRequested += OnCosmeticDeleteRequested;
            _view.FilterByBrandRequested += OnFilterByBrandRequested;
            _view.FilterExpensiveRequested += OnFilterExpensiveRequested;
        }

        /// <summary>
        /// Выполняет начальную инициализацию данных.
        /// Заполняет базу данных тестовыми данными, если она пуста, и обновляет список продуктов в View.
        /// </summary>
        private void InitializeData()
        {
            SeedData();
            RefreshCosmeticsList();
        }

        /// <summary>
        /// Обеспечивает наличие начальных данных для демонстрации работы приложения.
        /// </summary>
        private void SeedData()
        {
            if (!_logic.GetAllCosmetics().Any())
            {
                _logic.Create(new Cosmetic("Superstay Matte Ink", Brand.Maybelline, Category.Помада, 899m, 24));
                _logic.Create(new Cosmetic("Pro Filt'r Soft Matte Foundation", Brand.Fenty_Beauty, Category.Тональный_крем, 4200m, 36));
                _logic.Create(new Cosmetic("Volume Express Mascara", Brand.Maybelline, Category.Тушь, 650m, 12));
                _logic.Create(new Cosmetic("Soft Matte Complete Concealer", Brand.NYX, Category.Консилер, 550m, 18));
            }
        }

        /// <summary>
        /// Обновляет список косметических продуктов в View.
        /// Получает все продукты из бизнес-логики и передает их во View для отображения.
        /// </summary>
        private void RefreshCosmeticsList()
        {
            var cosmetics = _logic.GetAllCosmetics();
            _view.DisplayCosmetics(cosmetics);
        }

        /// <summary>
        /// Обрабатывает событие запроса загрузки данных.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void OnLoadRequested(object? sender, EventArgs e)
        {
            try
            {
                RefreshCosmeticsList();
            }
            catch (Exception ex)
            {
                _view.DisplayError($"Ошибка загрузки: {ex.Message}");
            }
        }

        /// <summary>
        /// Обрабатывает событие выбора косметического продукта по идентификатору.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="id">Идентификатор выбранного продукта.</param>
        private void OnCosmeticSelected(object? sender, int id)
        {
            try
            {
                var cosmetic = _logic.ReadById(id);
                if (cosmetic != null)
                {
                    _view.PopulateForm(cosmetic);
                }
                else
                {
                    _view.DisplayError("Продукт не найден");
                }
            }
            catch (Exception ex)
            {
                _view.DisplayError($"Ошибка поиска: {ex.Message}");
            }
        }

        /// <summary>
        /// Обрабатывает событие запроса на создание нового косметического продукта.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="cosmetic">Объект Cosmetic для создания.</param>
        private void OnCosmeticCreateRequested(object? sender, Cosmetic cosmetic)
        {
            try
            {
                ValidateCosmetic(cosmetic);
                _logic.Create(cosmetic);
                RefreshCosmeticsList();
                _view.ClearForm();
                _view.DisplayMessage("Продукт создан");
            }
            catch (Exception ex)
            {
                _view.DisplayError($"Ошибка создания: {ex.Message}");
            }
        }

        /// <summary>
        /// Обрабатывает событие запроса на обновление существующего косметического продукта.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="cosmetic">Объект Cosmetic с обновленными данными.</param>
        private void OnCosmeticUpdateRequested(object? sender, Cosmetic cosmetic)
        {
            try
            {
                ValidateCosmetic(cosmetic);
                _logic.Update(cosmetic);
                RefreshCosmeticsList();
                _view.ClearForm();
                _view.DisplayMessage("Продукт обновлен");
            }
            catch (Exception ex)
            {
                _view.DisplayError($"Ошибка обновления: {ex.Message}");
            }
        }

        /// <summary>
        /// Обрабатывает событие запроса на удаление косметического продукта.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="id">Идентификатор продукта для удаления.</param>
        private void OnCosmeticDeleteRequested(object? sender, int id)
        {
            try
            {
                _logic.Delete(id);
                RefreshCosmeticsList();
                _view.ClearForm();
                _view.DisplayMessage("Продукт удален");
            }
            catch (Exception ex)
            {
                _view.DisplayError($"Ошибка удаления: {ex.Message}");
            }
        }

        /// <summary>
        /// Обрабатывает событие запроса фильтрации продуктов по бренду.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="brand">Бренд для фильтрации.</param>
        private void OnFilterByBrandRequested(object? sender, Brand brand)
        {
            try
            {
                var cosmetics = _logic.GetCosmeticsByBrand(brand);
                _view.DisplayCosmetics(cosmetics);
                _view.DisplayMessage($"Фильтр по бренду: {brand}");
            }
            catch (Exception ex)
            {
                _view.DisplayError($"Ошибка фильтрации: {ex.Message}");
            }
        }

        /// <summary>
        /// Обрабатывает событие запроса фильтрации дорогих продуктов.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="priceThreshold">Пороговая стоимость для фильтрации.</param>
        private void OnFilterExpensiveRequested(object? sender, decimal priceThreshold)
        {
            try
            {
                var cosmetics = _logic.GetExpensiveCosmetics(priceThreshold);
                _view.DisplayCosmetics(cosmetics);
                _view.DisplayMessage($"Фильтр: дороже {priceThreshold:C}");
            }
            catch (Exception ex)
            {
                _view.DisplayError($"Ошибка фильтрации: {ex.Message}");
            }
        }

        /// <summary>
        /// Валидирует объект Cosmetic перед выполнением операций создания или обновления.
        /// </summary>
        /// <param name="cosmetic">Объект Cosmetic для валидации.</param>
        /// <exception cref="ArgumentNullException">Выбрасывается, если cosmetic равен null.</exception>
        /// <exception cref="ArgumentException">Выбрасывается при нарушении правил валидации.</exception>
        private void ValidateCosmetic(Cosmetic cosmetic)
        {
            if (cosmetic == null)
                throw new ArgumentNullException(nameof(cosmetic));

            if (string.IsNullOrWhiteSpace(cosmetic.Name))
                throw new ArgumentException("Название не может быть пустым");

            if (cosmetic.Price <= 0)
                throw new ArgumentException("Цена должна быть положительной");

            if (cosmetic.ExpiryInMonths <= 0)
                throw new ArgumentException("Срок годности должен быть положительным");
        }
    }
}