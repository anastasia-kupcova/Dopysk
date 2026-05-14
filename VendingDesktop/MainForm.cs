using System;
using System.Drawing;
using System.Windows.Forms;
using VendingDesktop.Controls;
using VendingDesktop.Services;

namespace VendingDesktop
{
    public partial class MainForm : Form
    {
        private ApiService _api;
        private NotificationService _notificationService;

        public MainForm(ApiService api)
        {
            InitializeComponent();
            _api = api;

            lblUserName.Text = "Иванов Иван";
            lblUserRole.Text = "Администратор";

            btnHome.Click += (s, e) => LoadControl(new HomeControl(_api));
            btnMonitor.Click += (s, e) => LoadControl(new MonitorControl(_api));
            btnAdmin.Click += (s, e) => LoadControl(new AdminControl(_api));
            btnLogout.Click += (s, e) => {
                if (MessageBox.Show("Выйти?", "Выход", MessageBoxButtons.YesNo) == DialogResult.Yes)
                { new Forms.LoginForm().Show(); this.Close(); }
            };

            LoadControl(new HomeControl(_api));

            _notificationService = new NotificationService(_api);
            _notificationService.StartMonitoring();
        }

        private void LoadControl(UserControl control)
        {
            panelContent.Controls.Clear();
            control.Dock = DockStyle.Fill;
            panelContent.Controls.Add(control);
        }
        private void panelUserInfo_Click(object sender, EventArgs e)
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            ToolStripMenuItem profileItem = new ToolStripMenuItem("👤 Профиль");
            ToolStripMenuItem settingsItem = new ToolStripMenuItem("⚙️ Настройки");
            ToolStripMenuItem logoutItem = new ToolStripMenuItem("🚪 Выйти");

            profileItem.Click += (s, ev) => ShowProfile();
            settingsItem.Click += (s, ev) => MessageBox.Show("Настройки в разработке", "Инфо");

            // ИСПРАВЛЕНО - без btnLogout_Click
            logoutItem.Click += (s, ev) => {
                if (MessageBox.Show("Выйти из системы?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var loginForm = new Forms.LoginForm();
                    loginForm.Show();
                    this.Close();
                }
            };

            menu.Items.Add(profileItem);
            menu.Items.Add(settingsItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(logoutItem);

            menu.Show(panelUserInfo, new Point(0, panelUserInfo.Height));
        }

        private void ShowProfile()
        {
            Form profileForm = new Form();
            profileForm.Text = "👤 Профиль пользователя";
            profileForm.Size = new Size(400, 350);
            profileForm.StartPosition = FormStartPosition.CenterParent;
            profileForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            profileForm.MaximizeBox = false;

            Label lblName = new Label() { Text = $"Имя: {lblUserName.Text}", Location = new Point(20, 30), Size = new Size(350, 30), Font = new Font("Segoe UI", 12) };
            Label lblRole = new Label() { Text = $"Роль: {lblUserRole.Text}", Location = new Point(20, 70), Size = new Size(350, 30), Font = new Font("Segoe UI", 12) };
            Label lblEmail = new Label() { Text = "Email: ivanov@company.ru", Location = new Point(20, 110), Size = new Size(350, 30), Font = new Font("Segoe UI", 12) };
            Label lblPhone = new Label() { Text = "Телефон: +7 (999) 123-45-67", Location = new Point(20, 150), Size = new Size(350, 30), Font = new Font("Segoe UI", 12) };

            Button btnClose = new Button() { Text = "Закрыть", Location = new Point(150, 250), Size = new Size(100, 40), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnClose.Click += (s, ev) => profileForm.Close();

            profileForm.Controls.Add(lblName);
            profileForm.Controls.Add(lblRole);
            profileForm.Controls.Add(lblEmail);
            profileForm.Controls.Add(lblPhone);
            profileForm.Controls.Add(btnClose);

            profileForm.ShowDialog();
        }
    }
}