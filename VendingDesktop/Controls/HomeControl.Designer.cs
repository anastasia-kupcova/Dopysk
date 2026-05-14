namespace VendingDesktop.Controls
{
    partial class HomeControl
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblEfficiencyValue = new System.Windows.Forms.Label();
            this.lblEfficiencySub = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panelStatusBar = new System.Windows.Forms.Panel();
            this.lblNetworkLegend = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panelSales = new System.Windows.Forms.Panel();
            this.lblSalesValue = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panelCollection = new System.Windows.Forms.Panel();
            this.lblCollectionValue = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panelService = new System.Windows.Forms.Panel();
            this.lblServiceValue = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnFilterQuantity = new System.Windows.Forms.Button();
            this.btnFilterSum = new System.Windows.Forms.Button();
            this.chartSales = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.listNews = new System.Windows.Forms.ListBox();
            this.label7 = new System.Windows.Forms.Label();

            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panelSales.SuspendLayout();
            this.panelCollection.SuspendLayout();
            this.panelService.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSales)).BeginInit();
            this.panel5.SuspendLayout();
            this.SuspendLayout();

            // panel1
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.lblEfficiencyValue);
            this.panel1.Controls.Add(this.lblEfficiencySub);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(20, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(370, 150);
            this.panel1.TabIndex = 0;

            // label1 (заголовок)
            this.label1.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(370, 35);
            this.label1.TabIndex = 0;
            this.label1.Text = "📈 Эффективность сети";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblEfficiencyValue
            this.lblEfficiencyValue.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblEfficiencyValue.ForeColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.lblEfficiencyValue.Location = new System.Drawing.Point(0, 40);
            this.lblEfficiencyValue.Name = "lblEfficiencyValue";
            this.lblEfficiencyValue.Size = new System.Drawing.Size(370, 60);
            this.lblEfficiencyValue.TabIndex = 1;
            this.lblEfficiencyValue.Text = "85%";
            this.lblEfficiencyValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblEfficiencySub
            this.lblEfficiencySub.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEfficiencySub.ForeColor = System.Drawing.Color.Gray;
            this.lblEfficiencySub.Location = new System.Drawing.Point(0, 105);
            this.lblEfficiencySub.Name = "lblEfficiencySub";
            this.lblEfficiencySub.Size = new System.Drawing.Size(370, 30);
            this.lblEfficiencySub.TabIndex = 2;
            this.lblEfficiencySub.Text = "Работает 42 из 50 аппаратов";
            this.lblEfficiencySub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // panel2
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.panelStatusBar);
            this.panel2.Controls.Add(this.lblNetworkLegend);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(410, 20);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(370, 150);
            this.panel2.TabIndex = 1;

            // label2
            this.label2.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(370, 35);
            this.label2.TabIndex = 0;
            this.label2.Text = "📊 Состояние сети";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // panelStatusBar
            this.panelStatusBar.BackColor = System.Drawing.Color.White;
            this.panelStatusBar.Location = new System.Drawing.Point(20, 50);
            this.panelStatusBar.Name = "panelStatusBar";
            this.panelStatusBar.Size = new System.Drawing.Size(330, 35);
            this.panelStatusBar.TabIndex = 1;

            // lblNetworkLegend
            this.lblNetworkLegend.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNetworkLegend.ForeColor = System.Drawing.Color.Gray;
            this.lblNetworkLegend.Location = new System.Drawing.Point(0, 100);
            this.lblNetworkLegend.Name = "lblNetworkLegend";
            this.lblNetworkLegend.Size = new System.Drawing.Size(370, 40);
            this.lblNetworkLegend.TabIndex = 2;
            this.lblNetworkLegend.Text = "🟢 Работает: 42   🔴 Не работает: 5   🔵 Обслуживание: 3";
            this.lblNetworkLegend.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // panel3
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.panelSales);
            this.panel3.Controls.Add(this.panelCollection);
            this.panel3.Controls.Add(this.panelService);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Location = new System.Drawing.Point(20, 190);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(760, 130);
            this.panel3.TabIndex = 2;

            // label3
            this.label3.BackColor = System.Drawing.Color.FromArgb(155, 89, 182);
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(760, 35);
            this.label3.TabIndex = 0;
            this.label3.Text = "📋 Сводка";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // panelSales
            this.panelSales.Controls.Add(this.lblSalesValue);
            this.panelSales.Controls.Add(this.label4);
            this.panelSales.Location = new System.Drawing.Point(10, 45);
            this.panelSales.Name = "panelSales";
            this.panelSales.Size = new System.Drawing.Size(240, 70);
            this.panelSales.TabIndex = 1;

            // label4
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label4.ForeColor = System.Drawing.Color.Gray;
            this.label4.Location = new System.Drawing.Point(0, 5);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(240, 25);
            this.label4.TabIndex = 0;
            this.label4.Text = "💰 Продажи";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblSalesValue
            this.lblSalesValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblSalesValue.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblSalesValue.Location = new System.Drawing.Point(0, 30);
            this.lblSalesValue.Name = "lblSalesValue";
            this.lblSalesValue.Size = new System.Drawing.Size(240, 35);
            this.lblSalesValue.TabIndex = 1;
            this.lblSalesValue.Text = "125 000 ₽";
            this.lblSalesValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // panelCollection
            this.panelCollection.Controls.Add(this.lblCollectionValue);
            this.panelCollection.Controls.Add(this.label6);
            this.panelCollection.Location = new System.Drawing.Point(260, 45);
            this.panelCollection.Name = "panelCollection";
            this.panelCollection.Size = new System.Drawing.Size(240, 70);
            this.panelCollection.TabIndex = 2;

            // label6
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label6.ForeColor = System.Drawing.Color.Gray;
            this.label6.Location = new System.Drawing.Point(0, 5);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(240, 25);
            this.label6.TabIndex = 0;
            this.label6.Text = "💵 Инкассация";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblCollectionValue
            this.lblCollectionValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCollectionValue.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblCollectionValue.Location = new System.Drawing.Point(0, 30);
            this.lblCollectionValue.Name = "lblCollectionValue";
            this.lblCollectionValue.Size = new System.Drawing.Size(240, 35);
            this.lblCollectionValue.TabIndex = 1;
            this.lblCollectionValue.Text = "87 500 ₽";
            this.lblCollectionValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // panelService
            this.panelService.Controls.Add(this.lblServiceValue);
            this.panelService.Controls.Add(this.label8);
            this.panelService.Location = new System.Drawing.Point(510, 45);
            this.panelService.Name = "panelService";
            this.panelService.Size = new System.Drawing.Size(240, 70);
            this.panelService.TabIndex = 3;

            // label8
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label8.ForeColor = System.Drawing.Color.Gray;
            this.label8.Location = new System.Drawing.Point(0, 5);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(240, 25);
            this.label8.TabIndex = 0;
            this.label8.Text = "🔧 Обслуживание";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblServiceValue
            this.lblServiceValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblServiceValue.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblServiceValue.Location = new System.Drawing.Point(0, 30);
            this.lblServiceValue.Name = "lblServiceValue";
            this.lblServiceValue.Size = new System.Drawing.Size(240, 35);
            this.lblServiceValue.TabIndex = 1;
            this.lblServiceValue.Text = "12 работ";
            this.lblServiceValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // panel4
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.Controls.Add(this.btnFilterQuantity);
            this.panel4.Controls.Add(this.btnFilterSum);
            this.panel4.Controls.Add(this.chartSales);
            this.panel4.Controls.Add(this.label5);
            this.panel4.Location = new System.Drawing.Point(20, 340);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(760, 220);
            this.panel4.TabIndex = 3;

            // label5
            this.label5.BackColor = System.Drawing.Color.FromArgb(241, 196, 15);
            this.label5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(0, 0);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.label5.Size = new System.Drawing.Size(760, 35);
            this.label5.TabIndex = 0;
            this.label5.Text = "📉 Динамика продаж за последние 10 дней";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // chartSales
            this.chartSales.Location = new System.Drawing.Point(10, 50);
            this.chartSales.Name = "chartSales";
            this.chartSales.Size = new System.Drawing.Size(640, 150);
            this.chartSales.TabIndex = 1;
            this.chartSales.AllowUserToAddRows = false;
            this.chartSales.ReadOnly = true;
            this.chartSales.RowHeadersVisible = false;
            this.chartSales.BackgroundColor = System.Drawing.Color.White;
            this.chartSales.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.chartSales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // btnFilterSum
            this.btnFilterSum.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnFilterSum.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilterSum.ForeColor = System.Drawing.Color.White;
            this.btnFilterSum.Location = new System.Drawing.Point(660, 55);
            this.btnFilterSum.Name = "btnFilterSum";
            this.btnFilterSum.Size = new System.Drawing.Size(85, 35);
            this.btnFilterSum.TabIndex = 2;
            this.btnFilterSum.Text = "По сумме";
            this.btnFilterSum.UseVisualStyleBackColor = false;

            // btnFilterQuantity
            this.btnFilterQuantity.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnFilterQuantity.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilterQuantity.ForeColor = System.Drawing.Color.White;
            this.btnFilterQuantity.Location = new System.Drawing.Point(660, 100);
            this.btnFilterQuantity.Name = "btnFilterQuantity";
            this.btnFilterQuantity.Size = new System.Drawing.Size(95, 35);
            this.btnFilterQuantity.TabIndex = 3;
            this.btnFilterQuantity.Text = "По количеству";
            this.btnFilterQuantity.UseVisualStyleBackColor = false;

            // panel5
            this.panel5.BackColor = System.Drawing.Color.White;
            this.panel5.Controls.Add(this.listNews);
            this.panel5.Controls.Add(this.label7);
            this.panel5.Location = new System.Drawing.Point(20, 580);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(760, 150);
            this.panel5.TabIndex = 4;

            // label7
            this.label7.BackColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this.label7.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(0, 0);
            this.label7.Name = "label7";
            this.label7.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.label7.Size = new System.Drawing.Size(760, 35);
            this.label7.TabIndex = 0;
            this.label7.Text = "📰 Новости";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // listNews
            this.listNews.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listNews.FormattingEnabled = true;
            this.listNews.ItemHeight = 23;
            this.listNews.Location = new System.Drawing.Point(10, 45);
            this.listNews.Name = "listNews";
            this.listNews.Size = new System.Drawing.Size(740, 96);
            this.listNews.TabIndex = 1;

            // HomeControl
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "HomeControl";
            this.Size = new System.Drawing.Size(850, 800);

            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panelSales.ResumeLayout(false);
            this.panelCollection.ResumeLayout(false);
            this.panelService.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartSales)).EndInit();
            this.panel5.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        // Объявление всех элементов (чтобы были доступны в коде)
        private System.Windows.Forms.Panel panel1, panel2, panel3, panel4, panel5, panelSales, panelCollection, panelService, panelStatusBar;
        private System.Windows.Forms.Label label1, label2, label3, label4, label5, label6, label7, label8;
        private System.Windows.Forms.Label lblEfficiencyValue, lblEfficiencySub, lblNetworkLegend;
        private System.Windows.Forms.Label lblSalesValue, lblCollectionValue, lblServiceValue;
        private System.Windows.Forms.Button btnFilterSum, btnFilterQuantity;
        private System.Windows.Forms.DataGridView chartSales;
        private System.Windows.Forms.ListBox listNews;
    }
}