using System;
using System.Windows.Forms;
using CosmeticApp.Bootstrap;

namespace CosmeticApp.Bootstrap
{
    class Program
    {
        [STAThread] 
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Console.WriteLine("=== ЗАПУСК ПРИЛОЖЕНИЯ ===");
            Console.WriteLine("1. Консольное приложение");
            Console.WriteLine("2. Windows Forms приложение");
            Console.Write("Выберите режим: ");

            var choice = Console.ReadLine();

            Console.WriteLine("\n=== ВЫБОР РЕПОЗИТОРИЯ ===");
            Console.WriteLine("1. Entity Framework");
            Console.WriteLine("2. Dapper");
            Console.Write("Выберите репозиторий: ");

            var repoChoice = Console.ReadLine();
            string repositoryType = repoChoice == "2" ? "Dapper" : "EntityFramework";

            if (choice == "2")
            {
                
                RunWinForms(repositoryType);
            }
            else
            {
                
                RunConsole(repositoryType);
            }
        }

        static void RunConsole(string repositoryType)
        {
            var consoleView = new CosmeticApp.ConsoleUI.ConsoleView();
            var presenter = ApplicationRunner.CreatePresenter(consoleView, repositoryType);
            consoleView.Run();
        }

        [STAThread] 
        static void RunWinForms(string repositoryType)
        {
            
            var mainForm = new CosmeticApp.WinForms.MainForm();

            
            var presenter = ApplicationRunner.CreatePresenter(mainForm, repositoryType);

            
            Application.Run(mainForm);
        }
    }
}