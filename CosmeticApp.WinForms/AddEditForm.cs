using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CosmeticApp.Model;

namespace CosmeticApp.WinForms
{
    /// <summary>
    /// Форма для добавления или редактирования косметического продукта
    /// </summary>
    public partial class AddEditForm : Form
    {
        private readonly Cosmetic? _cosmetic;
        private readonly bool _isEditMode;

        /// <summary>
        /// Получает созданный или отредактированный косметический продукт
        /// </summary>
        public Cosmetic? Cosmetic { get; private set; }

        /// <summary>
        /// Инициализирует новый экземпляр формы AddEditForm
        /// </summary>
        /// <param name="cosmetic">Существующий продукт для редактирования (null для создания нового)</param>
        public AddEditForm(Cosmetic? cosmetic = null)
        {
            InitializeComponent();
            _cosmetic = cosmetic;
            _isEditMode = cosmetic != null;
            InitializeForm();
            ApplyPinkTheme();
        }

        /// <summary>
        /// Применяет розовую цветовую схему к форме
        /// </summary>
        private void ApplyPinkTheme()
        {
            panelMain.BackColor = Color.FromArgb(255, 253, 245, 250);
            labelTitle.BackColor = Color.FromArgb(255, 199, 21, 133);

            foreach (Control control in panelMain.Controls)
            {
                if (control is Label label && label != labelTitle)
                {
                    label.ForeColor = Color.FromArgb(255, 75, 0, 100);
                }
            }

            buttonSave.BackColor = Color.FromArgb(255, 255, 105, 180);
            buttonSave.ForeColor = Color.White;
            buttonSave.FlatStyle = FlatStyle.Flat;
            buttonSave.FlatAppearance.BorderSize = 0;

            buttonCancel.BackColor = Color.FromArgb(255, 219, 112, 147);
            buttonCancel.ForeColor = Color.White;
            buttonCancel.FlatStyle = FlatStyle.Flat;
            buttonCancel.FlatAppearance.BorderSize = 0;

            textBoxName.BorderStyle = BorderStyle.FixedSingle;
            comboBoxBrand.FlatStyle = FlatStyle.Flat;
            comboBoxCategory.FlatStyle = FlatStyle.Flat;
        }

        /// <summary>
        /// Инициализирует состояние формы в зависимости от режима (добавление/редактирование)
        /// </summary>
        private void InitializeForm()
        {
            comboBoxBrand.DataSource = Enum.GetValues(typeof(Brand)).Cast<Brand>().ToList();
            comboBoxCategory.DataSource = Enum.GetValues(typeof(Category)).Cast<Category>().ToList();

            if (_isEditMode && _cosmetic != null)
            {
                this.Text = "Редактирование продукта";
                labelTitle.Text = "Редактирование продукта";
                textBoxName.Text = _cosmetic.Name;
                numericUpDownPrice.Value = _cosmetic.Price;
                numericUpDownExpiry.Value = _cosmetic.ExpiryInMonths;
                comboBoxBrand.SelectedItem = _cosmetic.Brand;
                comboBoxCategory.SelectedItem = _cosmetic.Category;
            }
            else
            {
                this.Text = "Добавление нового продукта";
                labelTitle.Text = "Добавление нового продукта";
            }
        }

        /// <summary>
        /// Обрабатывает событие нажатия кнопки сохранения
        /// </summary>
        private void buttonSave_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text.Trim();
            decimal price = numericUpDownPrice.Value;
            int expiry = (int)numericUpDownExpiry.Value;
            Brand brand = (Brand)(comboBoxBrand.SelectedItem ?? Brand.Loreal);
            Category category = (Category)(comboBoxCategory.SelectedItem ?? Category.Помада);

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Название не может быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxName.Focus();
                return;
            }

            if (_isEditMode && _cosmetic != null)
            {
                Cosmetic = new Cosmetic(name, brand, category, price, expiry)
                {
                    Id = _cosmetic.Id
                };
            }
            else
            {
                Cosmetic = new Cosmetic(name, brand, category, price, expiry);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        /// <summary>
        /// Обрабатывает событие нажатия кнопки отмены
        /// </summary>
        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}