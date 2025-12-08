using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using CosmeticApp.Model;
using CosmeticApp.Shared;

namespace CosmeticApp.WinForms
{
    public partial class MainForm : Form, ICosmeticView
    {
        
        public event EventHandler LoadRequested = null!;
        public event EventHandler<int> CosmeticSelected = null!;
        public event EventHandler<Cosmetic> CosmeticCreateRequested = null!;
        public event EventHandler<Cosmetic> CosmeticUpdateRequested = null!;
        public event EventHandler<int> CosmeticDeleteRequested = null!;
        public event EventHandler<Brand> FilterByBrandRequested = null!;
        public event EventHandler<decimal> FilterExpensiveRequested = null!;

        public MainForm()
        {
            InitializeComponent();
            InitializeDataGridView();
            ApplyPinkTheme();

            
            this.Load += MainForm_Load;
        }

        private void ApplyPinkTheme()
        {
            this.BackColor = Color.FromArgb(255, 253, 245, 250);

            panelHeader.BackColor = Color.FromArgb(255, 219, 112, 147);
            labelHeader.ForeColor = Color.White;
            labelHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);

            buttonAdd.BackColor = Color.FromArgb(255, 255, 105, 180);
            buttonUpdate.BackColor = Color.FromArgb(255, 255, 128, 171);
            buttonDelete.BackColor = Color.FromArgb(255, 219, 112, 147);

            Color filterButtonColor = Color.FromArgb(255, 255, 182, 193);
            buttonFind.BackColor = filterButtonColor;
            buttonShowByBrand.BackColor = filterButtonColor;
            buttonShowExpensive.BackColor = filterButtonColor;
            buttonShowAll.BackColor = filterButtonColor;

            var buttons = new[] {
                buttonAdd, buttonUpdate, buttonDelete,
                buttonFind, buttonShowByBrand, buttonShowExpensive, buttonShowAll
            };

            foreach (var button in buttons)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.ForeColor = Color.White;
                button.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
                button.Cursor = Cursors.Hand;
            }
        }

        private void InitializeDataGridView()
        {
            dataGridViewCosmetics.AutoGenerateColumns = false;
            dataGridViewCosmetics.Columns.Clear();
            dataGridViewCosmetics.BackgroundColor = Color.FromArgb(255, 253, 245, 250);
            dataGridViewCosmetics.BorderStyle = BorderStyle.None;
            dataGridViewCosmetics.EnableHeadersVisualStyles = false;

            dataGridViewCosmetics.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 50
            });
            dataGridViewCosmetics.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Название",
                DataPropertyName = "Name",
                Width = 150
            });
            dataGridViewCosmetics.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Бренд",
                DataPropertyName = "Brand",
                Width = 100
            });
            dataGridViewCosmetics.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Категория",
                DataPropertyName = "Category",
                Width = 120
            });
            dataGridViewCosmetics.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Цена",
                DataPropertyName = "Price",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" },
                Width = 80
            });
            dataGridViewCosmetics.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Срок годности",
                DataPropertyName = "ExpiryInMonths",
                Width = 120
            });

            dataGridViewCosmetics.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewCosmetics.ReadOnly = true;
            dataGridViewCosmetics.MultiSelect = false;
            dataGridViewCosmetics.AllowUserToAddRows = false;
            dataGridViewCosmetics.AllowUserToDeleteRows = false;
            dataGridViewCosmetics.AllowUserToResizeRows = false;
        }

        public void DisplayCosmetics(IEnumerable<Cosmetic> cosmetics)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<IEnumerable<Cosmetic>>(DisplayCosmetics), cosmetics);
                return;
            }

            var cosmeticsList = cosmetics?.ToList() ?? new List<Cosmetic>();
            dataGridViewCosmetics.DataSource = cosmeticsList;
            UpdateStatusBar(cosmeticsList.Count);
        }

        public void DisplayMessage(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(DisplayMessage), message);
                return;
            }

            MessageBox.Show(message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void DisplayError(string error)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(DisplayError), error);
                return;
            }

            MessageBox.Show(error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void ClearForm()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ClearForm));
                return;
            }

            dataGridViewCosmetics.ClearSelection();
        }

        public void PopulateForm(Cosmetic cosmetic)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<Cosmetic>(PopulateForm), cosmetic);
                return;
            }

            if (cosmetic != null)
            {
                foreach (DataGridViewRow row in dataGridViewCosmetics.Rows)
                {
                    if (row.DataBoundItem is Cosmetic rowCosmetic && rowCosmetic.Id == cosmetic.Id)
                    {
                        row.Selected = true;
                        dataGridViewCosmetics.FirstDisplayedScrollingRowIndex = row.Index;
                        break;
                    }
                }
            }
        }

        private void UpdateStatusBar(int itemCount)
        {
            statusLabel.Text = $"Продукты: {itemCount}";
        }

        
        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadRequested?.Invoke(this, EventArgs.Empty); 
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditForm();
            if (addForm.ShowDialog() == DialogResult.OK && addForm.Cosmetic != null)
            {
                CosmeticCreateRequested?.Invoke(this, addForm.Cosmetic);
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridViewCosmetics.SelectedRows.Count == 0)
            {
                DisplayError("Выберите продукт для редактирования.");
                return;
            }

            var selectedCosmetic = (Cosmetic)dataGridViewCosmetics.SelectedRows[0].DataBoundItem;
            var editForm = new AddEditForm(selectedCosmetic);
            if (editForm.ShowDialog() == DialogResult.OK && editForm.Cosmetic != null)
            {
                CosmeticUpdateRequested?.Invoke(this, editForm.Cosmetic);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewCosmetics.SelectedRows.Count == 0)
            {
                DisplayError("Выберите продукт для удаления.");
                return;
            }

            var selectedCosmetic = (Cosmetic)dataGridViewCosmetics.SelectedRows[0].DataBoundItem;
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить продукт '{selectedCosmetic.Name}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                CosmeticDeleteRequested?.Invoke(this, selectedCosmetic.Id);
            }
        }

        private void buttonFind_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox("Введите ID продукта:", "Поиск по ID", "");
            if (int.TryParse(input, out int id))
            {
                CosmeticSelected?.Invoke(this, id);
            }
            else if (!string.IsNullOrEmpty(input))
            {
                DisplayError("Неверный формат ID. Введите число.");
            }
        }

        
        private void buttonShowAll_Click(object sender, EventArgs e)
        {
            LoadRequested?.Invoke(this, EventArgs.Empty); 
        }

        private void buttonShowByBrand_Click(object sender, EventArgs e)
        {
            var brands = Enum.GetValues(typeof(Brand)).Cast<Brand>().ToList();
            string brandList = string.Join("\n", brands.Select((b, i) => $"{i + 1}. {b}"));
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Выберите бренд:\n{brandList}",
                "Фильтр по бренду",
                "");

            if (int.TryParse(input, out int brandIndex) && brandIndex > 0 && brandIndex <= brands.Count)
            {
                Brand selectedBrand = brands[brandIndex - 1];
                FilterByBrandRequested?.Invoke(this, selectedBrand);
            }
            else if (!string.IsNullOrEmpty(input))
            {
                DisplayError("Неверный выбор бренда.");
            }
        }

        private void buttonShowExpensive_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox("Введите минимальную цену:", "Дорогие продукты", "1500");
            if (decimal.TryParse(input, out decimal threshold))
            {
                FilterExpensiveRequested?.Invoke(this, threshold);
            }
            else if (!string.IsNullOrEmpty(input))
            {
                DisplayError("Неверный формат цены.");
            }
        }

        private void labelHeader_Click(object sender, EventArgs e)
        {
            // Пустой метод для дизайнера
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show(
                "Вы уверены, что хотите выйти из приложения?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}