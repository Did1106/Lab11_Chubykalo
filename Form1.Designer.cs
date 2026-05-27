namespace Lab11_Chubykalo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dataGridViewMain = new System.Windows.Forms.DataGridView();
            this.dataGridViewReports = new System.Windows.Forms.DataGridView();
            this.dataGridViewSearch = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtClientName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtService = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.btnRep1 = new System.Windows.Forms.Button();
            this.btnRep2 = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();

            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReports)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSearch)).BeginInit();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(784, 461);

            // tabPage1 (Введення)
            this.tabPage1.Controls.Add(this.dataGridViewMain);
            this.tabPage1.Controls.Add(this.txtClientName);
            this.tabPage1.Controls.Add(this.txtPhone);
            this.tabPage1.Controls.Add(this.txtService);
            this.tabPage1.Controls.Add(this.txtPrice);
            this.tabPage1.Controls.Add(this.btnAdd);
            this.tabPage1.Location = new System.Drawing.Point(4, 24);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(776, 433);
            this.tabPage1.Text = "Клієнти та Замовлення";

            this.dataGridViewMain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewMain.Location = new System.Drawing.Point(8, 6);
            this.dataGridViewMain.Name = "dataGridViewMain";
            this.dataGridViewMain.Size = new System.Drawing.Size(760, 300);

            this.txtClientName.Location = new System.Drawing.Point(8, 320);
            this.txtClientName.Text = "ПІБ Клієнта";
            this.txtClientName.Size = new System.Drawing.Size(150, 23);

            this.txtPhone.Location = new System.Drawing.Point(164, 320);
            this.txtPhone.Text = "Телефон";
            this.txtPhone.Size = new System.Drawing.Size(120, 23);

            this.txtService.Location = new System.Drawing.Point(290, 320);
            this.txtService.Text = "Послуга (напр. Прання)";
            this.txtService.Size = new System.Drawing.Size(180, 23);

            this.txtPrice.Location = new System.Drawing.Point(476, 320);
            this.txtPrice.Text = "Ціна";
            this.txtPrice.Size = new System.Drawing.Size(100, 23);

            this.btnAdd.Location = new System.Drawing.Point(582, 319);
            this.btnAdd.Size = new System.Drawing.Size(186, 25);
            this.btnAdd.Text = "Додати замовлення";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // tabPage2 (Звіти)
            this.tabPage2.Controls.Add(this.dataGridViewReports);
            this.tabPage2.Controls.Add(this.btnRep1);
            this.tabPage2.Controls.Add(this.btnRep2);
            this.tabPage2.Location = new System.Drawing.Point(4, 24);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(776, 433);
            this.tabPage2.Text = "Звіти";

            this.dataGridViewReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewReports.Location = new System.Drawing.Point(8, 50);
            this.dataGridViewReports.Size = new System.Drawing.Size(760, 375);

            this.btnRep1.Location = new System.Drawing.Point(8, 10);
            this.btnRep1.Size = new System.Drawing.Size(370, 30);
            this.btnRep1.Text = "Звіт 1: Виручка за видами послуг";
            this.btnRep1.Click += new System.EventHandler(this.btnRep1_Click);

            this.btnRep2.Location = new System.Drawing.Point(398, 10);
            this.btnRep2.Size = new System.Drawing.Size(370, 30);
            this.btnRep2.Text = "Звіт 2: Кількість замовлень за статусом";
            this.btnRep2.Click += new System.EventHandler(this.btnRep2_Click);

            // tabPage3 (Пошук)
            this.tabPage3.Controls.Add(this.dataGridViewSearch);
            this.tabPage3.Controls.Add(this.txtSearch);
            this.tabPage3.Controls.Add(this.btnSearch);
            this.tabPage3.Location = new System.Drawing.Point(4, 24);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(776, 433);
            this.tabPage3.Text = "Пошук";

            this.dataGridViewSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSearch.Location = new System.Drawing.Point(8, 50);
            this.dataGridViewSearch.Size = new System.Drawing.Size(760, 375);

            this.txtSearch.Location = new System.Drawing.Point(8, 15);
            this.txtSearch.Size = new System.Drawing.Size(200, 23);
            this.txtSearch.Text = "Введіть телефон...";

            this.btnSearch.Location = new System.Drawing.Point(220, 14);
            this.btnSearch.Size = new System.Drawing.Size(150, 25);
            this.btnSearch.Text = "Пошук замовлень";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "БД Пральня - Лабораторна 11 (Варіант 25)";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReports)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSearch)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dataGridViewMain;
        private System.Windows.Forms.DataGridView dataGridViewReports;
        private System.Windows.Forms.DataGridView dataGridViewSearch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtClientName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtService;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Button btnRep1;
        private System.Windows.Forms.Button btnRep2;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
    }
}