using System.Drawing;
using System.Windows.Forms;

namespace VendingDesktop.Controls
{
    partial class AdminControl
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
            // ЗАГОЛОВОК
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTitle.Text = "⚙️ Администрирование торговых автоматов";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.AutoSize = true;

            // Панель фильтра
            this.panelFilter = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblPageSize = new System.Windows.Forms.Label();
            this.cmbPageSize = new System.Windows.Forms.ComboBox();

            // Таблица
            this.dgvMachines = new System.Windows.Forms.DataGridView();

            // Панель пагинации
            this.panelPagination = new System.Windows.Forms.Panel();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblTotalInfo = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnLoadCsv = new System.Windows.Forms.Button();

            this.panelFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachines)).BeginInit();
            this.panelPagination.SuspendLayout();
            this.SuspendLayout();

            // panelFilter
            this.panelFilter.BackColor = System.Drawing.Color.White;
            this.panelFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFilter.Location = new System.Drawing.Point(20, 60);
            this.panelFilter.Size = new System.Drawing.Size(800, 55);

            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSearch.Location = new System.Drawing.Point(10, 18);
            this.lblSearch.Text = "Название автомата:";

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(150, 15);
            this.txtSearch.Size = new System.Drawing.Size(200, 26);

            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(360, 12);
            this.btnSearch.Size = new System.Drawing.Size(80, 30);
            this.btnSearch.Text = "Найти";

            this.lblPageSize.AutoSize = true;
            this.lblPageSize.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPageSize.Location = new System.Drawing.Point(470, 18);
            this.lblPageSize.Text = "Показывать:";

            this.cmbPageSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPageSize.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPageSize.Items.AddRange(new object[] { "10", "25", "50", "100" });
            this.cmbPageSize.Location = new System.Drawing.Point(560, 13);
            this.cmbPageSize.Size = new System.Drawing.Size(70, 28);
            this.cmbPageSize.SelectedIndex = 0;

            this.panelFilter.Controls.Add(this.lblSearch);
            this.panelFilter.Controls.Add(this.txtSearch);
            this.panelFilter.Controls.Add(this.btnSearch);
            this.panelFilter.Controls.Add(this.lblPageSize);
            this.panelFilter.Controls.Add(this.cmbPageSize);

            // dgvMachines
            this.dgvMachines.Location = new System.Drawing.Point(20, 130);
            this.dgvMachines.Size = new System.Drawing.Size(800, 370);
            this.dgvMachines.BackgroundColor = System.Drawing.Color.White;
            this.dgvMachines.AllowUserToAddRows = false;
            this.dgvMachines.AllowUserToDeleteRows = false;
            this.dgvMachines.ReadOnly = true;
            this.dgvMachines.RowHeadersVisible = false;

            this.dgvMachines.Columns.Add("colNumber", "№");
            this.dgvMachines.Columns.Add("colId", "ID");
            this.dgvMachines.Columns.Add("colName", "Имя");
            this.dgvMachines.Columns.Add("colModel", "Модель");
            this.dgvMachines.Columns.Add("colCompany", "Компания");
            this.dgvMachines.Columns.Add("colModem", "Модем");
            this.dgvMachines.Columns.Add("colAddress", "Адрес/Место");
            this.dgvMachines.Columns.Add("colDate", "В работе с");
            this.dgvMachines.Columns.Add("colActions", "Действия");

            // panelPagination
            this.panelPagination.Location = new System.Drawing.Point(20, 510);
            this.panelPagination.Size = new System.Drawing.Size(800, 45);

            this.btnPrev.Text = "◀ Назад";
            this.btnPrev.Size = new Size(80, 30);
            this.btnPrev.Location = new Point(0, 8);
            this.btnPrev.Enabled = false;

            this.btnNext.Text = "Вперед ▶";
            this.btnNext.Size = new Size(80, 30);
            this.btnNext.Location = new Point(90, 8);
            this.btnNext.Enabled = false;

            this.lblTotalInfo.Text = "Записей: 0 | Страница 0 из 0";
            this.lblTotalInfo.Location = new Point(190, 15);
            this.lblTotalInfo.AutoSize = true;

            this.btnAdd.Text = "📁 Добавить ТА";
            this.btnAdd.Size = new Size(110, 35);
            this.btnAdd.Location = new Point(600, 5);
            this.btnAdd.BackColor = Color.FromArgb(46, 204, 113);
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.FlatStyle = FlatStyle.Flat;

            this.btnLoadCsv.Text = "📂 Загрузить CSV";
            this.btnLoadCsv.Size = new Size(110, 35);
            this.btnLoadCsv.Location = new Point(720, 5);
            this.btnLoadCsv.BackColor = Color.FromArgb(241, 196, 15);
            this.btnLoadCsv.ForeColor = Color.White;
            this.btnLoadCsv.FlatStyle = FlatStyle.Flat;

            this.panelPagination.Controls.Add(this.btnPrev);
            this.panelPagination.Controls.Add(this.btnNext);
            this.panelPagination.Controls.Add(this.lblTotalInfo);
            this.panelPagination.Controls.Add(this.btnAdd);
            this.panelPagination.Controls.Add(this.btnLoadCsv);

            // AdminControl
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.panelFilter);
            this.Controls.Add(this.dgvMachines);
            this.Controls.Add(this.panelPagination);
            this.Name = "AdminControl";
            this.Size = new System.Drawing.Size(850, 600);

            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachines)).EndInit();
            this.panelPagination.ResumeLayout(false);
            this.panelPagination.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblPageSize;
        private System.Windows.Forms.ComboBox cmbPageSize;
        private System.Windows.Forms.DataGridView dgvMachines;
        private System.Windows.Forms.Panel panelPagination;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblTotalInfo;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnLoadCsv;
    }
}