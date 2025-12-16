using System.Windows;
using Ninject;
using CosmeticApp.Logic;
using CosmeticApp.Presenter.ViewModels;

namespace CosmeticApp.WPF
{
    /// <summary>
    /// WPF-приложение для управления косметикой
    /// </summary>
    public partial class App : Application
    {
        private readonly string _repositoryType;

        /// <summary>
        /// Инициализирует новый экземпляр приложения с типом репозитория по умолчанию
        /// </summary>
        public App() : this("EntityFramework") { }

        /// <summary>
        /// Инициализирует новый экземпляр приложения с указанным типом репозитория
        /// </summary>
        /// <param name="repositoryType">Тип репозитория для использования ("EntityFramework" или "Dapper")</param>
        public App(string repositoryType)
        {
            _repositoryType = repositoryType;
        }

        /// <summary>
        /// Обрабатывает событие запуска приложения.
        /// Настраивает Ninject контейнер, создает ViewModel и отображает главное окно
        /// </summary>
        /// <param name="e">Аргументы события запуска приложения</param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var kernel = new StandardKernel(new RepositoryModule(_repositoryType));
            var logic = kernel.Get<ICosmeticLogic>();
            var viewModel = new MainViewModel(logic);

            var mainWindow = new Views.MainWindow();
            mainWindow.DataContext = viewModel;

            mainWindow.Show();
        }
    }
}