using System;
using System.Collections.Generic;
using System.Linq;
using CosmeticApp.Model;
using CosmeticApp.Shared;

namespace CosmeticApp.ConsoleUI
{
    public class ConsoleView : ICosmeticView
    {
        private bool _isRunning = true;

        // События интерфейса - ВЕРНЫЕ ИМЕНА!
        public event EventHandler LoadRequested = null!;
        public event EventHandler<int> CosmeticSelected = null!;
        public event EventHandler<Cosmetic> CosmeticCreateRequested = null!;
        public event EventHandler<Cosmetic> CosmeticUpdateRequested = null!;
        public event EventHandler<int> CosmeticDeleteRequested = null!;
        public event EventHandler<Brand> FilterByBrandRequested = null!;
        public event EventHandler<decimal> FilterExpensiveRequested = null!;

        public void Run()
        {
            LoadRequested?.Invoke(this, EventArgs.Empty);

            while (_isRunning)
            {
                ShowMenu();
                ProcessMenuChoice();
            }
        }

        private void ShowMenu()
        {
            Console.Clear();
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
                    Console.WriteLine("До свидания!");
                    return;
                default:
                    DisplayError("Неверный выбор");
                    break;
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        #region Методы для взаимодействия с пользователем

        private void AddCosmetic()
        {
            Console.WriteLine("\n--- Добавление продукта ---");
            var cosmetic = ReadCosmeticFromConsole();
            CosmeticCreateRequested?.Invoke(this, cosmetic);
        }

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

        #endregion

        #region Реализация ICosmeticView

        public void DisplayCosmetics(IEnumerable<Cosmetic> cosmetics)
        {
            Console.WriteLine("\n=== СПИСОК ПРОДУКТОВ ===");

            if (!cosmetics.Any())
            {
                Console.WriteLine("Нет продуктов");
                return;
            }

            foreach (var cosmetic in cosmetics)
            {
                Console.WriteLine(cosmetic);
            }
        }

        public void PopulateForm(Cosmetic cosmetic)
        {
            Console.WriteLine($"\nНайден продукт: {cosmetic}");
        }

        public void DisplayMessage(string message)
        {
            Console.WriteLine($"\n✓ {message}");
        }

        public void DisplayError(string error)
        {
            Console.WriteLine($"\n✗ {error}");
        }

        public void ClearForm()
        {
            // Для консоли не требуется очистка формы
        }

        #endregion
    }
}