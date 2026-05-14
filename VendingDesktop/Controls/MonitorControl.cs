using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using VendingDesktop.Services;

using VendingDesktop;  // для ToastManager

namespace VendingDesktop.Controls
{
    public partial class MonitorControl : UserControl
    {
        private ApiService _api;
        private List<dynamic> allMachines;
        private List<dynamic> filteredMachines;

        public MonitorControl(ApiService api)
        {
            InitializeComponent();
            _api = api;

            // Настройка таблицы
            dgvMachines.AutoGenerateColumns = false;
            dgvMachines.RowPrePaint += DgvMachines_RowPrePaint;

            // Подписка на события
            btnApply.Click += (s, e) => ApplyFilters();

            // Загружаем тестовые данные (пока API не работает)
            LoadTestData();

            // Тестовые уведомления
            Timer testTimer = new Timer();
            testTimer.Interval = 2000;
            testTimer.Tick += (s, e) => {
                testTimer.Stop();
                ShowTestNotifications();
            };
            testTimer.Start();
        }


        private void ShowTestNotifications()
        {
            ToastManager.Show("Добро пожаловать в систему мониторинга!", ToastType.Info);

            Timer t = new Timer();
            t.Interval = 3000;
            t.Tick += (s, e) => {
                t.Stop();
                ToastManager.Show("В автомате ТА-101 заканчиваются чипсы (осталось 3 шт.)", ToastType.Warning);
            };
            t.Start();

            Timer t2 = new Timer();
            t2.Interval = 8000;
            t2.Tick += (s, e) => {
                t2.Stop();
                ToastManager.Show("КРИТИЧЕСКАЯ ОШИБКА: ТА-105 потерял связь!", ToastType.Critical);
            };
            t2.Start();
        }

        private void DgvMachines_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex % 2 != 0 && e.RowIndex < dgvMachines.Rows.Count)
                dgvMachines.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
        }

        private async void LoadData()
        {
            try
            {
                var result = await _api.Get<dynamic>("api/VendingMachines");
                if (result != null)
                {
                    if (result.items != null)
                        allMachines = new List<dynamic>(result.items);
                    else if (result is IEnumerable<dynamic>)
                        allMachines = new List<dynamic>(result);
                    else
                        allMachines = new List<dynamic>();
                }
                else
                {
                    allMachines = new List<dynamic>();
                }
            }
            catch
            {
                LoadTestData();
            }

            filteredMachines = new List<dynamic>(allMachines);
            UpdateTable();
        }

        private void LoadTestData()
        {
            allMachines = new List<dynamic>();
            Random rand = new Random();
            string[] locations = { "ТЦ Мега", "Офис Небо", "ЖК Солнечный", "БЦ Высоцкий", "Вокзал", "Университет", "Аэропорт", "ТЦ Галерея" };
            string[] statuses = { "Работает", "Не работает", "На обслуживании" };
            string[] connections = { "4G", "5G", "WiFi" };
            string[] extras = { "Норма", "Низкий запас", "Требуется ТО", "Критическая ошибка" };

            for (int i = 0; i < locations.Length; i++)
            {
                allMachines.Add(new
                {
                    id = i + 1,
                    name = locations[i],
                    status = statuses[i % 3],
                    connection = connections[i % 3],
                    extra = extras[i % 4],  // ← ДОБАВЬ ЭТУ СТРОКУ
                    load = rand.Next(40, 100) + "%",
                    money = rand.Next(1000, 25000),
                    events = i % 4 == 0 ? "Низкий запас" : "Норма",
                    equipment = "✅ OK",
                    info = statuses[i % 3] == "Работает" ? "🟢 Норма" : (statuses[i % 3] == "Не работает" ? "🔴 Ошибка" : "🔵 Планово")
                });
            }

            filteredMachines = new List<dynamic>(allMachines);
            UpdateTable();
        }

        private void ApplyFilters()
        {
            if (allMachines == null || allMachines.Count == 0)
            {
                filteredMachines = new List<dynamic>();
                UpdateTable();
                return;
            }

            string selectedStatus = cmbStatus.SelectedItem?.ToString() ?? "Все";
            string selectedConnection = cmbConnection.SelectedItem?.ToString() ?? "Все";
            string selectedAdditional = cmbAdditional.SelectedItem?.ToString() ?? "Все";

            filteredMachines = allMachines.Where(m =>
                (selectedStatus == "Все" || m.status.ToString() == selectedStatus.Replace("🟢 ", "").Replace("🔴 ", "").Replace("🔵 ", "")) &&
                (selectedConnection == "Все" || m.connection.ToString() == selectedConnection.Replace("📶 ", "")) &&
                (selectedAdditional == "Все" || (m.extra != null && m.extra.ToString() == selectedAdditional.Replace("⚠️ ", "").Replace("🔧 ", "").Replace("❌ ", "")))
            ).ToList();

            UpdateTable();
        }

        private void UpdateTable()
        {
            dgvMachines.Rows.Clear();

            if (filteredMachines == null || filteredMachines.Count == 0)
            {
                panelEmpty.Visible = true;
                dgvMachines.Visible = false;
                lblTotalMachines.Text = "Итого автоматов: 0";
                lblTotalMoney.Text = "Денег в автоматах: 0 ₽";
                return;
            }

            panelEmpty.Visible = false;
            dgvMachines.Visible = true;

            int totalMoney = 0;

            for (int i = 0; i < filteredMachines.Count; i++)
            {
                var m = filteredMachines[i];
                totalMoney += m.money;

                int rowIndex = dgvMachines.Rows.Add();
                DataGridViewRow row = dgvMachines.Rows[rowIndex];

                // Цвет строки в зависимости от статуса
                Color backColor = Color.White;
                if (m.status.ToString() == "Работает")
                    backColor = Color.FromArgb(220, 255, 220);
                else if (m.status.ToString() == "Не работает")
                    backColor = Color.FromArgb(255, 220, 220);
                else if (m.status.ToString() == "На обслуживании")
                    backColor = Color.FromArgb(220, 220, 255);

                row.DefaultCellStyle.BackColor = backColor;

                // Заполнение колонок
                row.Cells["colNumber"].Value = i + 1;
                row.Cells["colTP"].Value = m.name;
                row.Cells["colConnection"].Value = GetConnectionIcon(m.connection.ToString());
                row.Cells["colLoad"].Value = m.load;
                row.Cells["colMoney"].Value = $"{m.money:N0} ₽";
                row.Cells["colEvents"].Value = m.events;
                row.Cells["colEquipment"].Value = m.equipment;
                row.Cells["colInfo"].Value = GetStatusIcon(m.status.ToString());
                string extraValue = m.extra != null ? m.extra.ToString() : "Норма";
                row.Cells["colExtra"].Value = GetExtraIcon(extraValue);
            }

            lblTotalMachines.Text = $"Итого автоматов: {filteredMachines.Count}";
            lblTotalMoney.Text = $"Денег в автоматах: {totalMoney:N0} ₽";
        }

        private string GetConnectionIcon(string connection)
        {
            switch (connection)
            {
                case "4G": return "📶 4G";
                case "5G": return "📶 5G";
                case "WiFi": return "📶 WiFi";
                default: return "📶 " + connection;
            }
        }

        private string GetStatusIcon(string status)
        {
            switch (status)
            {
                case "Работает": return "🟢 Работает";
                case "Не работает": return "🔴 Не работает";
                case "На обслуживании": return "🔵 Обслуживание";
                default: return status;
            }
        }

        private string GetExtraIcon(string extra)
        {
            switch (extra)
            {
                case "Низкий запас": return "⚠️ " + extra;
                case "Требуется ТО": return "🔧 " + extra;
                case "Критическая ошибка": return "❌ " + extra;
                default: return extra;
            }
        }
    }
}