using System.Windows;
using System.Windows.Controls;
using CosmeticApp.Logic;
using CosmeticApp.Model;
using CosmeticApp.Presenter.ViewModels;
using Ninject;

namespace CosmeticApp.WPF.Views
{
    /// <summary>
    /// Главное окно WPF приложения для управления косметикой
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Инициализирует новый экземпляр главного окна
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик события загрузки окна.
        /// Инициализирует Ninject контейнер и устанавливает DataContext
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var kernel = new StandardKernel(new CosmeticApp.Logic.RepositoryModule());
            var logic = kernel.Get<ICosmeticLogic>();

            DataContext = new MainViewModel(logic);
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Добавить".
        /// Открывает диалоговое окно для добавления нового продукта
        /// </summary>
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddEditDialog();
            if (dialog.ShowDialog() == true && dialog.CosmeticDto != null)
            {
                if (DataContext is MainViewModel vm)
                {
                    vm.AddNewCosmetic(dialog.CosmeticDto);
                }
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Фильтр по бренду".
        /// Открывает диалоговое окно для выбора бренда фильтрации
        /// </summary>
        private void FilterByBrandButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = CreateSimpleBrandDialog();
            dialog.ShowDialog();
        }

        /// <summary>
        /// Создает диалоговое окно для выбора бренда фильтрации
        /// </summary>
        /// <returns>Настроенное окно диалога выбора бренда</returns>
        private Window CreateSimpleBrandDialog()
        {
            var dialog = new Window
            {
                Title = "Выберите бренд",
                Width = 300,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize
            };

            var stackPanel = new StackPanel { Margin = new Thickness(10) };
            var title = new TextBlock
            {
                Text = "Выберите бренд для фильтрации:",
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 10)
            };
            stackPanel.Children.Add(title);

            var brands = System.Enum.GetValues(typeof(Brand));
            foreach (Brand brand in brands)
            {
                var button = new Button
                {
                    Content = brand.ToString().Replace("_", " "),
                    Tag = brand,
                    Margin = new Thickness(0, 5, 0, 0),
                    Padding = new Thickness(10),
                    HorizontalAlignment = HorizontalAlignment.Stretch
                };

                button.Click += (s, args) =>
                {
                    var selectedBrand = (Brand)((Button)s).Tag;
                    if (DataContext is MainViewModel vm)
                    {
                        vm.FilterByBrand(selectedBrand);
                    }
                    dialog.DialogResult = true;
                    dialog.Close();
                };

                stackPanel.Children.Add(button);
            }

            var cancelButton = new Button
            {
                Content = "Отмена",
                Margin = new Thickness(0, 20, 0, 0),
                Padding = new Thickness(10),
                HorizontalAlignment = HorizontalAlignment.Stretch
            };

            cancelButton.Click += (s, args) =>
            {
                dialog.DialogResult = false;
                dialog.Close();
            };

            stackPanel.Children.Add(cancelButton);
            dialog.Content = stackPanel;

            return dialog;
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Обновить".
        /// Открывает диалоговое окно для редактирования выбранного продукта
        /// </summary>
        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel vm && vm.SelectedCosmetic != null)
            {
                var dialog = new AddEditDialog(vm.SelectedCosmetic);
                if (dialog.ShowDialog() == true && dialog.CosmeticDto != null)
                {
                    vm.SelectedCosmetic.Name = dialog.CosmeticDto.Name;
                    vm.SelectedCosmetic.Brand = dialog.CosmeticDto.Brand;
                    vm.SelectedCosmetic.Category = dialog.CosmeticDto.Category;
                    vm.SelectedCosmetic.Price = dialog.CosmeticDto.Price;
                    vm.SelectedCosmetic.ExpiryInMonths = dialog.CosmeticDto.ExpiryInMonths;

                    if (vm.UpdateCommand.CanExecute(null))
                    {
                        vm.UpdateCommand.Execute(null);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите продукт для редактирования", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}