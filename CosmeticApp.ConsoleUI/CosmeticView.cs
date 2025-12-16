using System;
using System.Collections.Generic;
using System.Linq;
using CosmeticApp.Model;
using CosmeticApp.Shared;

namespace CosmeticApp.ConsoleUI
{
    /// <summary>
    /// Консольное представление (View) для приложения управления косметикой.
    /// Реализует интерфейс ICosmeticView для взаимодействия с презентером.
    /// </summary>
    public class ConsoleView : ICosmeticView
    {
        private bool _isRunning = true;

        /// <summary>
        /// Событие, возникающее при запросе загрузки данных о косметике
        /// </summary>
        public event EventHandler LoadRequested = null!;

        /// <summary>
        /// Событие, возникающее при выборе конкретного косметического продукта по ID
        /// </summary>
        public event EventHandler<int> CosmeticSelected = null!;

        /// <summary>
        /// Событие, возникающее при запросе создания нового косметического продукта
        /// </summary>
        public event EventHandler<Cosmetic> CosmeticCreateRequested = null!;

        /// <summary>
        /// Событие, возникающее при запросе обновления существующего косметического продукта
        /// </summary>
        public event EventHandler<Cosmetic> CosmeticUpdateRequested = null!;

        /// <summary>
        /// Событие, возникающее при запросе удаления косметического продукта по ID
        /// </summary>
        public event EventHandler<int> CosmeticDeleteRequested = null!;

        /// <summary>
        /// Событие, возникающее при запросе фильтрации продуктов по бренду
        /// </summary>
        public event EventHandler<Brand> FilterByBrandRequested = null!;

        /// <summary>
        /// Событие, возникающее при запросе фильтрации дорогих продуктов по цене
        /// </summary>
        public event EventHandler<decimal> FilterExpensiveRequested = null!;

        /// <summary>
        /// Запускает основной цикл работы консольного приложения
        /// </summary>
        public void Run()
        {
            LoadRequested?.Invoke(this, EventArgs.Empty);

            while (_isRunning)
            {
                ShowMenu();
                ProcessMenuChoice();
            }
        }

        /// <summary>
        /// Отображает главное меню приложения
        /// </summary>
        private void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("--- ТЕКУЩИЙ АССОРТИМЕНТ ---");
            LoadRequested?.Invoke(this, EventArgs.Empty);

            Console.WriteLine("=== КОСМЕТИЧЕСКИЙ МАГАЗИН ===");
            Console.WriteLine("1. Показать все продукты");
            Console.WriteLine("2. Добавить продукт");
            Console.WriteLine("3. Найти продукт по ID");
            Console.WriteLine("4. Обновить продукт");
            Console.WriteLine("5. Удалить продукт");
            Console.WriteLine("6. Показать продукты по бренду");
            Console.WriteLine("7. Показать дорогие продукты (> 1500 руб.)");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите опцию: ");
        }

        /// <summary>
        /// Обрабатывает выбор пользователя из главного меню
        /// </summary>
        private void ProcessMenuChoice()
        {
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    LoadRequested?.Invoke(this, EventArgs.Empty);
                    break;
                case "2":
                    AddCosmetic();
                    break;
                case "3":
                    FindCosmetic();
                    break;
                case "4":
                    UpdateCosmetic();
                    break;
                case "5":
                    DeleteCosmetic();
                    break;
                case "6":
                    FilterByBrand();
                    break;
                case "7":
                    FilterExpensiveRequested?.Invoke(this, 1500m);
                    break;
                case "0":
                    _isRunning = false;
                    Console.WriteLine("До свидания! Хорошего дня!");
                    return;
                default:
                    DisplayError("Неверный выбор");
                    break;
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        /// <summary>
        /// Запрашивает данные для добавления нового косметического продукта
        /// </summary>
        private void AddCosmetic()
        {
            Console.WriteLine("\n--- Добавление продукта ---");
            var cosmetic = ReadCosmeticFromConsole();
            CosmeticCreateRequested?.Invoke(this, cosmetic);
        }

        /// <summary>
        /// Запрашивает ID для поиска конкретного косметического продукта
        /// </summary>
        private void FindCosmetic()
        {
            Console.Write("\nВведите ID продукта: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                CosmeticSelected?.Invoke(this, id);
            }
            else
            {
                DisplayError("Некорректный ID");
            }
        }

        /// <summary>
        /// Запрашивает ID и новые данные для обновления существующего продукта
        /// </summary>
        private void UpdateCosmetic()
        {
            Console.Write("\nВведите ID продукта для обновления: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                CosmeticSelected?.Invoke(this, id);

                Console.WriteLine("\nВведите новые данные:");
                var updatedCosmetic = ReadCosmeticFromConsole();
                updatedCosmetic.Id = id;

                CosmeticUpdateRequested?.Invoke(this, updatedCosmetic);
            }
            else
            {
                DisplayError("Некорректный ID");
            }
        }

        /// <summary>
        /// Запрашивает ID для удаления косметического продукта
        /// </summary>
        private void DeleteCosmetic()
        {
            Console.Write("\nВведите ID продукта для удаления: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                CosmeticDeleteRequested?.Invoke(this, id);
            }
            else
            {
                DisplayError("Некорректный ID");
            }
        }

        /// <summary>
        /// Запрашивает бренд для фильтрации продуктов
        /// </summary>
        private void FilterByBrand()
        {
            Console.WriteLine("\nВыберите бренд:");
            var brands = Enum.GetValues(typeof(Brand));
            for (int i = 0; i < brands.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {brands.GetValue(i)}");
            }

            Console.Write("Введите номер: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= brands.Length)
            {
                Brand selectedBrand = (Brand)brands.GetValue(index - 1);
                FilterByBrandRequested?.Invoke(this, selectedBrand);
            }
            else
            {
                DisplayError("Некорректный выбор");
            }
        }

        /// <summary>
        /// Считывает данные о косметическом продукте с консоли
        /// </summary>
        /// <returns>Созданный объект Cosmetic</returns>
        private Cosmetic ReadCosmeticFromConsole()
        {
            Console.Write("Название: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Цена: ");
            decimal price = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("Срок годности (мес.): ");
            int expiry = int.Parse(Console.ReadLine() ?? "0");

            Console.WriteLine("Бренд:");
            var brands = Enum.GetValues(typeof(Brand));
            for (int i = 0; i < brands.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {brands.GetValue(i)}");
            }
            int brandChoice = int.Parse(Console.ReadLine() ?? "0");
            Brand brand = (Brand)brands.GetValue(brandChoice - 1);

            Console.WriteLine("Категория:");
            var categories = Enum.GetValues(typeof(Category));
            for (int i = 0; i < categories.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {categories.GetValue(i)}");
            }
            int categoryChoice = int.Parse(Console.ReadLine() ?? "0");
            Category category = (Category)categories.GetValue(categoryChoice - 1);

            return new Cosmetic(name, brand, category, price, expiry);
        }

        /// <summary>
        /// Отображает список косметических продуктов
        /// </summary>
        /// <param name="cosmetics">Коллекция косметических продуктов для отображения</param>
        public void DisplayCosmetics(IEnumerable<Cosmetic> cosmetics)
        {
            if (!cosmetics.Any())
            {
                Console.WriteLine("Нет продуктов в ассортименте");
                return;
            }

            foreach (var cosmetic in cosmetics)
            {
                Console.WriteLine($"  • {cosmetic}");
            }

            Console.WriteLine($"\nВсего: {cosmetics.Count()} продукт(ов)");
            Console.WriteLine(new string('─', 50));
        }

        /// <summary>
        /// Заполняет форму данными о конкретном косметическом продукте
        /// </summary>
        /// <param name="cosmetic">Косметический продукт для отображения</param>
        public void PopulateForm(Cosmetic cosmetic)
        {
            Console.WriteLine($"\nНайден продукт: {cosmetic}");
        }

        /// <summary>
        /// Отображает информационное сообщение
        /// </summary>
        /// <param name="message">Текст сообщения</param>
        public void DisplayMessage(string message)
        {
            Console.WriteLine($"\n✓ {message}");
        }

        /// <summary>
        /// Отображает сообщение об ошибке
        /// </summary>
        /// <param name="error">Текст ошибки</param>
        public void DisplayError(string error)
        {
            Console.WriteLine($"\n✗ {error}");
        }

        /// <summary>
        /// Очищает форму ввода (в консольной версии не используется)
        /// </summary>
        public void ClearForm()
        {// для консоли не нужна очистка формы
        }
    }
}