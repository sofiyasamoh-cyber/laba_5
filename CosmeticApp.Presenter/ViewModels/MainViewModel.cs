using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using CosmeticApp.Logic;
using CosmeticApp.Model;

namespace CosmeticApp.Presenter.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly ICosmeticLogic _logic;
        private CosmeticDto _selectedCosmetic;
        private string _statusMessage;

        public ObservableCollection<CosmeticDto> Cosmetics { get; private set; }

        public CosmeticDto SelectedCosmetic
        {
            get => _selectedCosmetic;
            set
            {
                if (_selectedCosmetic != value) 
                {
                    _selectedCosmetic = value;
                    OnPropertyChanged();

                    (UpdateCommand as RelayCommand)?.RaiseCanExecuteChanged();
                    (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoadCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand FilterByBrandCommand { get; }
        public ICommand FilterExpensiveCommand { get; }

        public MainViewModel(ICosmeticLogic logic)
        {
            _logic = logic ?? throw new ArgumentNullException(nameof(logic));

            Cosmetics = new ObservableCollection<CosmeticDto>();

            LoadCommand = new RelayCommand(ExecuteLoad);
            AddCommand = new RelayCommand(ExecuteAdd);
            UpdateCommand = new RelayCommand(ExecuteUpdate, CanExecuteUpdate);
            DeleteCommand = new RelayCommand(ExecuteDelete, CanExecuteDelete);
            FilterByBrandCommand = new RelayCommand(ExecuteFilterByBrand);
            FilterExpensiveCommand = new RelayCommand(ExecuteFilterExpensive);

            ExecuteLoad();
        }

        private void ExecuteLoad()
        {
            try
            {
                Cosmetics.Clear();
                var domainCosmetics = _logic.GetAllCosmetics();

                foreach (var domain in domainCosmetics)
                {
                    Cosmetics.Add(CosmeticDto.FromDomain(domain));
                }

                StatusMessage = $"Загружено {Cosmetics.Count} продуктов";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private void ExecuteAdd()
        {
            StatusMessage = "Нажмите 'Новый продукт' для добавления";
        }

        private void ExecuteUpdate()
        {
            if (SelectedCosmetic == null) return;

            try
            {
                var domain = SelectedCosmetic.ToDomain();
                _logic.Update(domain);
                StatusMessage = $"Продукт '{SelectedCosmetic.Name}' обновлен";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка обновления: {ex.Message}";
            }
        }

        private bool CanExecuteUpdate()
        {
            return SelectedCosmetic != null;
        }

        private void ExecuteDelete()
        {
            if (SelectedCosmetic == null) return;

            try
            {
                _logic.Delete(SelectedCosmetic.Id);
                Cosmetics.Remove(SelectedCosmetic);
                SelectedCosmetic = null;
                StatusMessage = "Продукт удален";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка удаления: {ex.Message}";
            }
        }

        private bool CanExecuteDelete()
        {
            return SelectedCosmetic != null;
        }

        private void ExecuteFilterByBrand()
        {
            StatusMessage = "Выберите бренд для фильтрации";
        }

        private void ExecuteFilterExpensive()
        {
            try
            {
                Cosmetics.Clear();
                var expensive = _logic.GetExpensiveCosmetics(1500m);

                foreach (var domain in expensive)
                {
                    Cosmetics.Add(CosmeticDto.FromDomain(domain));
                }

                StatusMessage = $"Дорогие продукты (>{1500} руб.): {Cosmetics.Count} шт.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка фильтрации: {ex.Message}";
            }
        }

        public void AddNewCosmetic(CosmeticDto dto)
        {
            try
            {
                var domain = dto.ToDomain();
                _logic.Create(domain);

                dto.Id = domain.Id;
                Cosmetics.Add(dto);

                StatusMessage = $"Продукт '{dto.Name}' добавлен";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка добавления: {ex.Message}";
            }
        }

        public void FilterByBrand(Brand brand)
        {
            try
            {
                Cosmetics.Clear();
                var filtered = _logic.GetCosmeticsByBrand(brand);

                foreach (var domain in filtered)
                {
                    Cosmetics.Add(CosmeticDto.FromDomain(domain));
                }

                StatusMessage = $"Бренд {brand}: {Cosmetics.Count} продуктов";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка фильтрации: {ex.Message}";
            }
        }
    }
}