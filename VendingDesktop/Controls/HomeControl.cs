using System;
using System.Drawing;
using System.Windows.Forms;
using VendingDesktop.Services;

namespace VendingDesktop.Controls
{
    public partial class HomeControl : UserControl
    {
        private ApiService _api;

        public HomeControl(ApiService api)
        {
            InitializeComponent();
            _api = api;

            // Настройка таблицы для графика
            chartSales.Columns.Clear();
            chartSales.Columns.Add("Day", "День");
            chartSales.Columns.Add("Sales", "Продажи");

            // Подписка на события
            btnFilterSum.Click += (s, e) => LoadChartData("sum");
            btnFilterQuantity.Click += (s, e) => LoadChartData("quantity");

            // Загрузка данных
            LoadDashboardData();
            LoadNews();
            LoadChartData("sum");
            this.Load += HomeControl_Load;
        }

        private void HomeControl_Load(object sender, EventArgs e)
        {
            LoadDashboardData();

            Timer refreshTimer = new Timer();
            refreshTimer.Interval = 30000;
            refreshTimer.Tick += (s, ev) => LoadDashboardData();
            refreshTimer.Start();
        }

        private async void LoadDashboardData()
        {
            try
            {
                var stats = await _api.Get<dynamic>("api/Dashboard/stats");
                if (stats != null)
                {
                    lblEfficiencyValue.Text = $"{stats.workingPercent}%";
                    lblEfficiencySub.Text = $"Работает {stats.workingCount} из {stats.totalCount} аппаратов";
                    lblSalesValue.Text = $"{stats.totalSales:N0} ₽";
                    lblCollectionValue.Text = $"{stats.totalCollection:N0} ₽";
                    lblServiceValue.Text = $"{stats.serviceCount} работ";
                    DrawStatusBar((int)stats.workingCount, (int)stats.brokenCount, (int)stats.maintenanceCount);
                }
            }
            catch
            {
                DrawStatusBar(42, 5, 3);
            }
        }

        private void DrawStatusBar(int working, int broken, int maintenance)
        {
            int total = working + broken + maintenance;
            if (total == 0) total = 1;

            int barWidth = 330;
            int workingWidth = (int)((working * 1.0 / total) * barWidth);
            int brokenWidth = (int)((broken * 1.0 / total) * barWidth);
            int maintenanceWidth = barWidth - workingWidth - brokenWidth;

            panelStatusBar.Controls.Clear();

            panelStatusBar.Controls.Add(new Panel()
            {
                Width = workingWidth,
                Height = 35,
                BackColor = Color.FromArgb(46, 204, 113),
                Location = new Point(0, 0)
            });

            panelStatusBar.Controls.Add(new Panel()
            {
                Width = brokenWidth,
                Height = 35,
                BackColor = Color.FromArgb(231, 76, 60),
                Location = new Point(workingWidth, 0)
            });

            panelStatusBar.Controls.Add(new Panel()
            {
                Width = maintenanceWidth,
                Height = 35,
                BackColor = Color.FromArgb(52, 152, 219),
                Location = new Point(workingWidth + brokenWidth, 0)
            });

            lblNetworkLegend.Text = $"🟢 Работает: {working}   🔴 Не работает: {broken}   🔵 Обслуживание: {maintenance}";
        }

        private void LoadChartData(string type)
        {
            chartSales.Rows.Clear();

            var data = new[] {
                ("День 1", 12500, 245), ("День 2", 13200, 278), ("День 3", 11800, 234),
                ("День 4", 14500, 301), ("День 5", 15800, 325), ("День 6", 16200, 341),
                ("День 7", 15900, 338), ("День 8", 17100, 367), ("День 9", 16800, 359),
                ("День 10", 18200, 389)
            };

            foreach (var d in data)
            {
                if (type == "sum")
                    chartSales.Rows.Add(d.Item1, $"{d.Item2:N0} ₽");
                else
                    chartSales.Rows.Add(d.Item1, d.Item3);
            }

            btnFilterSum.BackColor = type == "sum" ? Color.FromArgb(52, 152, 219) : Color.FromArgb(52, 73, 94);
            btnFilterQuantity.BackColor = type == "quantity" ? Color.FromArgb(52, 152, 219) : Color.FromArgb(52, 73, 94);
        }

        private void LoadNews()
        {
            listNews.Items.Clear();
            listNews.Items.Add("📢 Новый вендинговый аппарат установлен в ТЦ 'Европа'");
            listNews.Items.Add("⚡ Акция: Скидка 20% на все снеки до конца недели!");
            listNews.Items.Add("🔧 Плановое обслуживание: 15.05.2026 в 10:00");
            listNews.Items.Add("📊 Рекорд продаж: Аппарат №142 побил рекорд месяца!");
            listNews.Items.Add("💡 Новинка: Оплата по QR-коду теперь доступна!");
        }
    }
}