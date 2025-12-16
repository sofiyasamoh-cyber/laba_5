using System;
using System.Windows;

namespace CosmeticApp.Bootstrap
{
    class Program
    {
        [STAThread]
        static void Main()
        {
            Console.WriteLine("=== ЗАПУСК ПРИЛОЖЕНИЯ ===");
            Console.WriteLine("1. Консольное приложение");
            Console.WriteLine("2. Windows Forms приложение");
            Console.WriteLine("3. WPF приложение (MVVM)");
            Console.Write("Выберите режим: ");

            var choice = Console.ReadLine();

            Console.WriteLine("\n=== ВЫБОР РЕПОЗИТОРИЯ ===");
            Console.WriteLine("1. Entity Framework");
            Console.WriteLine("2. Dapper");
            Console.Write("Выберите репозиторий: ");

            var repoChoice = Console.ReadLine();
            string repositoryType = repoChoice == "2" ? "Dapper" : "EntityFramework";

            switch (choice)
            {
                case "1":
                    RunConsole(repositoryType);
                    break;
                case "2":
                    RunWinForms(repositoryType);
                    break;
                case "3":
                    RunWPF(repositoryType);
                    break;
                default:
                    Console.WriteLine("Неверный выбор. Запускаю WPF...");
                    RunWPF(repositoryType);
                    break;
            }
        }

        /// <summary>
        /// Запускает консольную версию приложения с указанным типом репозитория
        /// </summary>
        static void RunConsole(string repositoryType)
        {
            var consoleView = new CosmeticApp.ConsoleUI.ConsoleView();
            var presenter = ApplicationRunner.CreatePresenter(consoleView, repositoryType);
            consoleView.Run();
        }

        /// <summary>
        /// Запускает Windows Forms приложение как отдельный процесс с параметром типа репозитория
        /// </summary>
        static void RunWinForms(string repositoryType)
        {
            System.Diagnostics.Process.Start("CosmeticApp.WinForms.exe", repositoryType);
        }

        /// <summary>
        /// Запускает WPF приложение, предварительно сохраняя тип репозитория в конфигурационный файл
        /// </summary>

        static void RunWPF(string repositoryType)
        {
            System.IO.File.WriteAllText("repository.config", repositoryType);

            var app = new CosmeticApp.WPF.App();
            app.Run();
        }
    }
}