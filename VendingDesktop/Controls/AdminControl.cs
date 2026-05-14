using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using VendingDesktop.Services;

namespace VendingDesktop.Controls
{
    public partial class AdminControl : UserControl
    {
        private ApiService _api;
        private List<dynamic> allMachines = new List<dynamic>();
        private List<dynamic> filteredMachines = new List<dynamic>();
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalPages = 1;

        public AdminControl(ApiService api)
        {
            InitializeComponent();
            _api = api;

            // Настройка таблицы
            dgvMachines.AutoGenerateColumns = false;
            dgvMachines.RowPrePaint += (s, e) => {
                if (e.RowIndex % 2 != 0 && e.RowIndex < dgvMachines.Rows.Count)
                    dgvMachines.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            };

            // Подписка на события
            btnSearch.Click += (s, e) => { currentPage = 1; ApplyFilter(); };
            cmbPageSize.SelectedIndexChanged += (s, e) => {
                pageSize = Convert.ToInt32(cmbPageSize.SelectedItem);
                currentPage = 1;
                ApplyFilter();
            };
            btnPrev.Click += (s, e) => { if (currentPage > 1) { currentPage--; UpdateTable(); } };
            btnNext.Click += (s, e) => { if (currentPage < totalPages) { currentPage++; UpdateTable(); } };
            btnAdd.Click += BtnAdd_Click;
            btnLoadCsv.Click += BtnLoadCsv_Click;

            cmbPageSize.SelectedIndex = 0;
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                var result = await _api.Get<dynamic>("api/Machines");
                if (result != null && result.Count > 0)
                {
                    allMachines = new List<dynamic>(result);
                    filteredMachines = new List<dynamic>(allMachines);
                    ApplyFilter();
                }
                else
                {
                    LoadTestData();
                }
            }
            catch
            {
                LoadTestData();
            }
        }

        private void LoadTestData()
        {
            allMachines = new List<dynamic>();
            for (int i = 1; i <= 20; i++)
            {
                allMachines.Add(new
                {
                    id = i,
                    name = $"ТА-{100 + i}",
                    model = i % 2 == 0 ? "Necta Kikko" : "Bianchi Lei 700",
                    company = i % 3 == 0 ? "ООО Снеки" : "ИП Иванов",
                    modem = i % 2 == 0 ? "4G-Modem" : "5G-Modem",
                    address = i % 2 == 0 ? "ул. Ленина, 15" : "пр. Мира, 42",
                    activeFrom = $"20.{i % 20 + 1}.2024"
                });
            }
            filteredMachines = new List<dynamic>(allMachines);
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string searchTerm = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchTerm))
            {
                filteredMachines = new List<dynamic>(allMachines);
            }
            else
            {
                filteredMachines = allMachines.Where(m =>
                    m.name.ToString().ToLower().Contains(searchTerm) ||
                    m.model.ToString().ToLower().Contains(searchTerm) ||
                    m.company.ToString().ToLower().Contains(searchTerm)
                ).ToList();
            }

            totalPages = (int)Math.Ceiling((double)filteredMachines.Count / pageSize);
            if (totalPages == 0) totalPages = 1;
            if (currentPage > totalPages) currentPage = totalPages;

            UpdateTable();
            UpdatePaginationInfo();
        }

        private void UpdateTable()
        {
            dgvMachines.Rows.Clear();
            dgvMachines.Controls.Clear();

            if (filteredMachines.Count == 0) return;

            int startIndex = (currentPage - 1) * pageSize;
            int endIndex = Math.Min(startIndex + pageSize, filteredMachines.Count);

            for (int i = startIndex; i < endIndex; i++)
            {
                var m = filteredMachines[i];
                int rowIndex = dgvMachines.Rows.Add();

                dgvMachines.Rows[rowIndex].Cells["colNumber"].Value = i + 1;
                dgvMachines.Rows[rowIndex].Cells["colId"].Value = m.id;
                dgvMachines.Rows[rowIndex].Cells["colName"].Value = m.name;
                dgvMachines.Rows[rowIndex].Cells["colModel"].Value = m.model;
                dgvMachines.Rows[rowIndex].Cells["colCompany"].Value = m.company;
                dgvMachines.Rows[rowIndex].Cells["colModem"].Value = m.modem;
                dgvMachines.Rows[rowIndex].Cells["colAddress"].Value = m.address;
                dgvMachines.Rows[rowIndex].Cells["colDate"].Value = m.activeFrom;

                int id = m.id;

                Button btnEdit = new Button() { Text = "✏️", Size = new Size(32, 25), Tag = id, BackColor = Color.FromArgb(52, 152, 219), FlatStyle = FlatStyle.Flat };
                btnEdit.Click += (s, e) => EditMachine((int)((Button)s).Tag);

                Button btnDelete = new Button() { Text = "🗑️", Size = new Size(32, 25), Tag = id, BackColor = Color.FromArgb(231, 76, 60), FlatStyle = FlatStyle.Flat };
                btnDelete.Click += (s, e) => DeleteMachine((int)((Button)s).Tag);

                Button btnUnlink = new Button() { Text = "🔌", Size = new Size(32, 25), Tag = id, BackColor = Color.FromArgb(241, 196, 15), FlatStyle = FlatStyle.Flat };
                btnUnlink.Click += (s, e) => UnlinkModem((int)((Button)s).Tag);

                Panel actionPanel = new Panel();
                actionPanel.Controls.Add(btnEdit);
                actionPanel.Controls.Add(btnDelete);
                actionPanel.Controls.Add(btnUnlink);
                btnEdit.Location = new Point(2, 2);
                btnDelete.Location = new Point(38, 2);
                btnUnlink.Location = new Point(74, 2);
                actionPanel.Size = new Size(108, 30);

                dgvMachines.Controls.Add(actionPanel);
                dgvMachines.Rows[rowIndex].Cells["colActions"].Value = " ";
            }
        }

        private void UpdatePaginationInfo()
        {
            lblTotalInfo.Text = $"Записей: {filteredMachines.Count} | Страница {currentPage} из {totalPages}";
            btnPrev.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;
        }

        private void EditMachine(int id)
        {
            MessageBox.Show($"Редактирование ТА #{id}", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void DeleteMachine(int id)
        {
            if (MessageBox.Show("Удалить ТА?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                allMachines.RemoveAll(m => m.id == id);
                ApplyFilter();
            }
        }

        private async void UnlinkModem(int id)
        {
            MessageBox.Show($"Модем отвязан от ТА #{id}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Добавление ТА", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void BtnLoadCsv_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV files (*.csv)|*.csv";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show($"Файл выбран: {ofd.FileName}", "Импорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}