namespace VendingDesktop.Controls
{
    partial class MonitorControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelFilters = new System.Windows.Forms.Panel();
            this.btnApply = new System.Windows.Forms.Button();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.cmbConnection = new System.Windows.Forms.ComboBox();
            this.cmbAdditional = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblConnection = new System.Windows.Forms.Label();
            this.lblAdditional = new System.Windows.Forms.Label();
            this.lblTotalMachines = new System.Windows.Forms.Label();
            this.lblTotalMoney = new System.Windows.Forms.Label();
            this.dgvMachines = new System.Windows.Forms.DataGridView();
            this.panelEmpty = new System.Windows.Forms.Panel();
            this.lblEmpty = new System.Windows.Forms.Label();

            this.panelFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachines)).BeginInit();
            this.panelEmpty.SuspendLayout();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(400, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📊 Монитор торговых автоматов";

            // panelFilters
            this.panelFilters.BackColor = System.Drawing.Color.White;
            this.panelFilters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFilters.Controls.Add(this.btnApply);
            this.panelFilters.Controls.Add(this.cmbStatus);
            this.panelFilters.Controls.Add(this.cmbConnection);
            this.panelFilters.Controls.Add(this.cmbAdditional);
            this.panelFilters.Controls.Add(this.lblStatus);
            this.panelFilters.Controls.Add(this.lblConnection);
            this.panelFilters.Controls.Add(this.lblAdditional);
            this.panelFilters.Location = new System.Drawing.Point(20, 70);
            this.panelFilters.Name = "panelFilters";
            this.panelFilters.Size = new System.Drawing.Size(800, 90);
            this.panelFilters.TabIndex = 1;

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStatus.Location = new System.Drawing.Point(15, 18);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(140, 23);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Общее состояние:";

            // cmbStatus
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStatus.Items.AddRange(new object[] { "Все", "🟢 Работает", "🔴 Не работает", "🔵 На обслуживании" });
            this.cmbStatus.Location = new System.Drawing.Point(160, 14);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(180, 31);
            this.cmbStatus.TabIndex = 1;
            this.cmbStatus.SelectedIndex = 0;

            // lblConnection
            this.lblConnection.AutoSize = true;
            this.lblConnection.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblConnection.Location = new System.Drawing.Point(370, 18);
            this.lblConnection.Name = "lblConnection";
            this.lblConnection.Size = new System.Drawing.Size(147, 23);
            this.lblConnection.TabIndex = 2;
            this.lblConnection.Text = "Тип подключения:";

            // cmbConnection
            this.cmbConnection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbConnection.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbConnection.Items.AddRange(new object[] { "Все", "📶 4G", "📶 5G", "📶 WiFi" });
            this.cmbConnection.Location = new System.Drawing.Point(520, 14);
            this.cmbConnection.Name = "cmbConnection";
            this.cmbConnection.Size = new System.Drawing.Size(150, 31);
            this.cmbConnection.TabIndex = 3;
            this.cmbConnection.SelectedIndex = 0;

            // lblAdditional
            this.lblAdditional.AutoSize = true;
            this.lblAdditional.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAdditional.Location = new System.Drawing.Point(15, 55);
            this.lblAdditional.Name = "lblAdditional";
            this.lblAdditional.Size = new System.Drawing.Size(130, 23);
            this.lblAdditional.TabIndex = 4;
            this.lblAdditional.Text = "Доп. статусы:";

            // cmbAdditional
            this.cmbAdditional.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAdditional.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbAdditional.Items.AddRange(new object[] { "Все", "⚠️ Низкий запас", "🔧 Требуется ТО", "❌ Критическая ошибка" });
            this.cmbAdditional.Location = new System.Drawing.Point(160, 51);
            this.cmbAdditional.Name = "cmbAdditional";
            this.cmbAdditional.Size = new System.Drawing.Size(180, 31);
            this.cmbAdditional.TabIndex = 5;
            this.cmbAdditional.SelectedIndex = 0;

            // btnApply
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApply.ForeColor = System.Drawing.Color.White;
            this.btnApply.Location = new System.Drawing.Point(680, 28);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(100, 40);
            this.btnApply.TabIndex = 6;
            this.btnApply.Text = "Применить";
            this.btnApply.UseVisualStyleBackColor = false;

            // lblTotalMachines
            this.lblTotalMachines.AutoSize = true;
            this.lblTotalMachines.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalMachines.ForeColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.lblTotalMachines.Location = new System.Drawing.Point(20, 175);
            this.lblTotalMachines.Name = "lblTotalMachines";
            this.lblTotalMachines.Size = new System.Drawing.Size(180, 28);
            this.lblTotalMachines.TabIndex = 2;
            this.lblTotalMachines.Text = "Итого автоматов: 0";

            // lblTotalMoney
            this.lblTotalMoney.AutoSize = true;
            this.lblTotalMoney.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalMoney.ForeColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.lblTotalMoney.Location = new System.Drawing.Point(250, 175);
            this.lblTotalMoney.Name = "lblTotalMoney";
            this.lblTotalMoney.Size = new System.Drawing.Size(200, 28);
            this.lblTotalMoney.TabIndex = 3;
            this.lblTotalMoney.Text = "Денег в автоматах: 0 ₽";

            // dgvMachines
            this.dgvMachines.AllowUserToAddRows = false;
            this.dgvMachines.AllowUserToDeleteRows = false;
            this.dgvMachines.BackgroundColor = System.Drawing.Color.White;
            this.dgvMachines.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMachines.Location = new System.Drawing.Point(20, 215);
            this.dgvMachines.Name = "dgvMachines";
            this.dgvMachines.ReadOnly = true;
            this.dgvMachines.RowHeadersVisible = false;
            this.dgvMachines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMachines.Size = new System.Drawing.Size(800, 350);
            this.dgvMachines.TabIndex = 4;

            // Колонки таблицы
            this.dgvMachines.Columns.Add("colNumber", "№");
            this.dgvMachines.Columns.Add("colTP", "ТП");
            this.dgvMachines.Columns.Add("colConnection", "Связь");
            this.dgvMachines.Columns.Add("colLoad", "Загрузка");
            this.dgvMachines.Columns.Add("colMoney", "Денежные средства");
            this.dgvMachines.Columns.Add("colEvents", "События");
            this.dgvMachines.Columns.Add("colEquipment", "Оборудование");
            this.dgvMachines.Columns.Add("colInfo", "Информация");
            this.dgvMachines.Columns.Add("colExtra", "Доп.");

            this.dgvMachines.Columns["colNumber"].Width = 45;
            this.dgvMachines.Columns["colTP"].Width = 80;
            this.dgvMachines.Columns["colConnection"].Width = 80;
            this.dgvMachines.Columns["colLoad"].Width = 80;
            this.dgvMachines.Columns["colMoney"].Width = 100;
            this.dgvMachines.Columns["colEvents"].Width = 100;
            this.dgvMachines.Columns["colEquipment"].Width = 90;
            this.dgvMachines.Columns["colInfo"].Width = 100;
            this.dgvMachines.Columns["colExtra"].Width = 80;

            // panelEmpty
            this.panelEmpty.BackColor = System.Drawing.Color.White;
            this.panelEmpty.Controls.Add(this.lblEmpty);
            this.panelEmpty.Location = new System.Drawing.Point(20, 215);
            this.panelEmpty.Name = "panelEmpty";
            this.panelEmpty.Size = new System.Drawing.Size(800, 350);
            this.panelEmpty.TabIndex = 5;
            this.panelEmpty.Visible = false;

            // lblEmpty
            this.lblEmpty.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblEmpty.ForeColor = System.Drawing.Color.Gray;
            this.lblEmpty.Location = new System.Drawing.Point(0, 140);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(800, 60);
            this.lblEmpty.TabIndex = 0;
            this.lblEmpty.Text = "🔍 Нет результатов по выбранным фильтрам\nИзмените параметры поиска";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // MonitorControl
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.Controls.Add(this.panelEmpty);
            this.Controls.Add(this.dgvMachines);
            this.Controls.Add(this.lblTotalMoney);
            this.Controls.Add(this.lblTotalMachines);
            this.Controls.Add(this.panelFilters);
            this.Controls.Add(this.lblTitle);
            this.Name = "MonitorControl";
            this.Size = new System.Drawing.Size(850, 600);

            this.panelFilters.ResumeLayout(false);
            this.panelFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachines)).EndInit();
            this.panelEmpty.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // Объявление элементов
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelFilters;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.ComboBox cmbConnection;
        private System.Windows.Forms.ComboBox cmbAdditional;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblConnection;
        private System.Windows.Forms.Label lblAdditional;
        private System.Windows.Forms.Label lblTotalMachines;
        private System.Windows.Forms.Label lblTotalMoney;
        private System.Windows.Forms.DataGridView dgvMachines;
        private System.Windows.Forms.Panel panelEmpty;
        private System.Windows.Forms.Label lblEmpty;
    }
}