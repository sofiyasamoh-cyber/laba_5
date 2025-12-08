using System;
using System.Collections.Generic;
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

        public CosmeticPresenter(ICosmeticView view, ICosmeticLogic logic)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _logic = logic ?? throw new ArgumentNullException(nameof(logic));

            SubscribeToViewEvents();
            InitializeData();
        }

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

        private void InitializeData()
        {
            SeedData();
            RefreshCosmeticsList();
        }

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

        private void RefreshCosmeticsList()
        {
            var cosmetics = _logic.GetAllCosmetics();
            _view.DisplayCosmetics(cosmetics);
        }

        #region Обработчики событий

        private void OnLoadRequested(object? sender, EventArgs e)
        {
            try
            {
                RefreshCosmeticsList();
                _view.DisplayMessage("Данные загружены");
            }
            catch (Exception ex)
            {
                _view.DisplayError($"Ошибка загрузки: {ex.Message}");
            }
        }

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

        #endregion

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