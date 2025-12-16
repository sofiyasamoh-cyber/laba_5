using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using CosmeticApp.Model;
using CosmeticApp.Presenter.ViewModels;

namespace CosmeticApp.WPF.Views
{
    /// <summary>
    /// Диалоговое окно для добавления или редактирования косметического продукта
    /// </summary>
    public partial class AddEditDialog : Window
    {
        /// <summary>
        /// Свойство для получения созданного или отредактированного CosmeticDto
        /// </summary>
        public CosmeticDto CosmeticDto { get; private set; }

        private readonly bool _isEditMode;

        /// <summary>
        /// Инициализирует новый экземпляр диалогового окна
        /// </summary>
        /// <param name="cosmeticToEdit">CosmeticDto для редактирования. Если null - режим добавления</param>
        public AddEditDialog(CosmeticDto cosmeticToEdit = null)
        {
            InitializeComponent();

            if (cosmeticToEdit != null)
            {
                _isEditMode = true;
                CosmeticDto = cosmeticToEdit;
                PopulateFields();
                Title = "Редактирование продукта";
            }
            else
            {
                _isEditMode = false;
                Title = "Добавление продукта";
            }

            Loaded += AddEditDialog_Loaded;
        }

        /// <summary>
        /// Заполняет поля формы данными из CosmeticDto (в режиме редактирования)
        /// </summary>
        private void PopulateFields()
        {
            txtName.Text = CosmeticDto.Name;
            txtPrice.Text = CosmeticDto.Price.ToString(CultureInfo.InvariantCulture);
            txtExpiry.Text = CosmeticDto.ExpiryInMonths.ToString();

            foreach (ComboBoxItem item in cbBrand.Items)
            {
                if (item.Content.ToString().Replace(" ", "_") == CosmeticDto.Brand.ToString())
                {
                    cbBrand.SelectedItem = item;
                    break;
                }
            }

            foreach (ComboBoxItem item in cbCategory.Items)
            {
                if (item.Content.ToString().Replace(" ", "_") == CosmeticDto.Category.ToString())
                {
                    cbCategory.SelectedItem = item;
                    break;
                }
            }
        }

        /// <summary>
        /// Обработчик события загрузки окна. Устанавливает фокус на поле ввода названия
        /// </summary>
        private void AddEditDialog_Loaded(object sender, RoutedEventArgs e)
        {
            txtName.Focus();
            txtName.SelectAll();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Сохранить".
        /// Проверяет валидность данных и сохраняет CosmeticDto
        /// </summary>
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название продукта", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtName.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену (положительное число)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPrice.Focus();
                txtPrice.SelectAll();
                return;
            }

            if (!int.TryParse(txtExpiry.Text, out int expiry) || expiry <= 0)
            {
                MessageBox.Show("Введите корректный срок годности (целое положительное число)", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtExpiry.Focus();
                txtExpiry.SelectAll();
                return;
            }

            string brandText = GetSelectedText(cbBrand);
            string categoryText = GetSelectedText(cbCategory);

            brandText = brandText.Replace(" ", "_");
            categoryText = categoryText.Replace(" ", "_");

            if (!Enum.TryParse(brandText, out Brand brand))
                brand = Brand.Loreal;

            if (!Enum.TryParse(categoryText, out Category category))
                category = Category.Помада;

            if (_isEditMode && CosmeticDto != null)
            {
                CosmeticDto.Name = txtName.Text.Trim();
                CosmeticDto.Brand = brand;
                CosmeticDto.Category = category;
                CosmeticDto.Price = price;
                CosmeticDto.ExpiryInMonths = expiry;
            }
            else
            {
                CosmeticDto = new CosmeticDto
                {
                    Name = txtName.Text.Trim(),
                    Brand = brand,
                    Category = category,
                    Price = price,
                    ExpiryInMonths = expiry
                };
            }

            DialogResult = true;
            Close();
        }

        /// <summary>
        /// Получает текст выбранного элемента ComboBox
        /// </summary>
        /// <param name="comboBox">ComboBox для получения выбранного текста</param>
        /// <returns>Текст выбранного элемента или пустая строка</returns>
        private string GetSelectedText(ComboBox comboBox)
        {
            if (comboBox.SelectedItem is ComboBoxItem item)
                return item.Content?.ToString() ?? "";

            return comboBox.SelectedItem?.ToString() ?? "";
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Отмена".
        /// Закрывает окно с отрицательным результатом
        /// </summary>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}