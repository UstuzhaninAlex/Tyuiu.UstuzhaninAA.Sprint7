namespace Tyuiu.UstuzhaninAA.Sprint7.Project.V11
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStripMain;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemFile;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemOpenCsv;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemSaveCsv;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparatorFile;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemExit;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemHelp;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemGuide;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemAbout;

        private System.Windows.Forms.ToolStrip toolStripActions;
        private System.Windows.Forms.ToolStripButton toolStripButtonOpen;
        private System.Windows.Forms.ToolStripButton toolStripButtonSave;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparatorActions1;
        private System.Windows.Forms.ToolStripButton toolStripButtonAdd;
        private System.Windows.Forms.ToolStripButton toolStripButtonDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparatorActions2;
        private System.Windows.Forms.ToolStripButton toolStripButtonGuide;
        private System.Windows.Forms.ToolStripButton toolStripButtonAbout;

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelFilter;
        private System.Windows.Forms.Label labelSearchTitle;
        private System.Windows.Forms.TextBox textBoxSearchQuery;
        private System.Windows.Forms.Label labelDepartmentTitle;
        private System.Windows.Forms.ComboBox comboBoxFilterDepartment;
        private System.Windows.Forms.Label labelSortTitle;
        private System.Windows.Forms.ComboBox comboBoxSortField;
        private System.Windows.Forms.CheckBox checkBoxSortAscending;

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabPageEmployees;
        private System.Windows.Forms.TabPage tabPageFamily;
        private System.Windows.Forms.TabPage tabPageDepartments;
        private System.Windows.Forms.TabPage tabPageStatistics;

        private System.Windows.Forms.DataGridView dataGridViewEmployees;
        private System.Windows.Forms.DataGridView dataGridViewFamily;
        private System.Windows.Forms.DataGridView dataGridViewDepartments;
        private System.Windows.Forms.Panel panelChartSalary;
        private System.Windows.Forms.Label labelStatsSummary;
        private System.Windows.Forms.ToolTip toolTipHint;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStripMain = new MenuStrip();
            toolStripMenuItemFile = new ToolStripMenuItem();
            toolStripMenuItemOpenCsv = new ToolStripMenuItem();
            toolStripMenuItemSaveCsv = new ToolStripMenuItem();
            toolStripSeparatorFile = new ToolStripSeparator();
            toolStripMenuItemExit = new ToolStripMenuItem();
            toolStripMenuItemHelp = new ToolStripMenuItem();
            toolStripMenuItemGuide = new ToolStripMenuItem();
            toolStripMenuItemAbout = new ToolStripMenuItem();
            toolStripActions = new ToolStrip();
            toolStripButtonOpen = new ToolStripButton();
            toolStripButtonSave = new ToolStripButton();
            toolStripSeparatorActions1 = new ToolStripSeparator();
            toolStripButtonAdd = new ToolStripButton();
            toolStripButtonDelete = new ToolStripButton();
            toolStripSeparatorActions2 = new ToolStripSeparator();
            toolStripButtonGuide = new ToolStripButton();
            toolStripButtonAbout = new ToolStripButton();
            flowLayoutPanelFilter = new FlowLayoutPanel();
            labelSearchTitle = new Label();
            textBoxSearchQuery = new TextBox();
            labelDepartmentTitle = new Label();
            comboBoxFilterDepartment = new ComboBox();
            labelSortTitle = new Label();
            comboBoxSortField = new ComboBox();
            checkBoxSortAscending = new CheckBox();
            tabControlMain = new TabControl();
            tabPageEmployees = new TabPage();
            dataGridViewEmployees = new DataGridView();
            tabPageFamily = new TabPage();
            dataGridViewFamily = new DataGridView();
            tabPageDepartments = new TabPage();
            dataGridViewDepartments = new DataGridView();
            tabPageStatistics = new TabPage();
            panelChartSalary = new Panel();
            labelStatsSummary = new Label();
            toolTipHint = new ToolTip(components);
            menuStripMain.SuspendLayout();
            toolStripActions.SuspendLayout();
            flowLayoutPanelFilter.SuspendLayout();
            tabControlMain.SuspendLayout();
            tabPageEmployees.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).BeginInit();
            tabPageFamily.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFamily).BeginInit();
            tabPageDepartments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDepartments).BeginInit();
            tabPageStatistics.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripMain
            // 
            menuStripMain.Items.AddRange(new ToolStripItem[] { toolStripMenuItemFile, toolStripMenuItemHelp });
            menuStripMain.Location = new Point(0, 0);
            menuStripMain.Name = "menuStripMain";
            menuStripMain.Size = new Size(1060, 24);
            menuStripMain.TabIndex = 4;
            // 
            // toolStripMenuItemFile
            // 
            toolStripMenuItemFile.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemOpenCsv, toolStripMenuItemSaveCsv, toolStripSeparatorFile, toolStripMenuItemExit });
            toolStripMenuItemFile.Name = "toolStripMenuItemFile";
            toolStripMenuItemFile.Size = new Size(48, 20);
            toolStripMenuItemFile.Text = "Файл";
            // 
            // toolStripMenuItemOpenCsv
            // 
            toolStripMenuItemOpenCsv.Name = "toolStripMenuItemOpenCsv";
            toolStripMenuItemOpenCsv.Size = new Size(203, 22);
            toolStripMenuItemOpenCsv.Text = "Открыть DataBase.csv";
            // 
            // toolStripMenuItemSaveCsv
            // 
            toolStripMenuItemSaveCsv.Name = "toolStripMenuItemSaveCsv";
            toolStripMenuItemSaveCsv.Size = new Size(203, 22);
            toolStripMenuItemSaveCsv.Text = "Сохранить DataBase.csv";
            // 
            // toolStripSeparatorFile
            // 
            toolStripSeparatorFile.Name = "toolStripSeparatorFile";
            toolStripSeparatorFile.Size = new Size(200, 6);
            // 
            // toolStripMenuItemExit
            // 
            toolStripMenuItemExit.Name = "toolStripMenuItemExit";
            toolStripMenuItemExit.Size = new Size(203, 22);
            toolStripMenuItemExit.Text = "Выход";
            // 
            // toolStripMenuItemHelp
            // 
            toolStripMenuItemHelp.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItemGuide, toolStripMenuItemAbout });
            toolStripMenuItemHelp.Name = "toolStripMenuItemHelp";
            toolStripMenuItemHelp.Size = new Size(65, 20);
            toolStripMenuItemHelp.Text = "Справка";
            // 
            // toolStripMenuItemGuide
            // 
            toolStripMenuItemGuide.Name = "toolStripMenuItemGuide";
            toolStripMenuItemGuide.Size = new Size(221, 22);
            toolStripMenuItemGuide.Text = "Руководство пользователя";
            // 
            // toolStripMenuItemAbout
            // 
            toolStripMenuItemAbout.Name = "toolStripMenuItemAbout";
            toolStripMenuItemAbout.Size = new Size(221, 22);
            toolStripMenuItemAbout.Text = "О программе";
            // 
            // toolStripActions
            // 
            toolStripActions.GripStyle = ToolStripGripStyle.Hidden;
            toolStripActions.Items.AddRange(new ToolStripItem[] { toolStripButtonOpen, toolStripButtonSave, toolStripSeparatorActions1, toolStripButtonAdd, toolStripButtonDelete, toolStripSeparatorActions2, toolStripButtonGuide, toolStripButtonAbout });
            toolStripActions.Location = new Point(0, 24);
            toolStripActions.Name = "toolStripActions";
            toolStripActions.Size = new Size(1060, 25);
            toolStripActions.TabIndex = 3;
            // 
            // toolStripButtonOpen
            // 
            toolStripButtonOpen.Name = "toolStripButtonOpen";
            toolStripButtonOpen.Size = new Size(82, 22);
            toolStripButtonOpen.Text = "Открыть CSV";
            toolStripButtonOpen.ToolTipText = "Открыть D:\\DataSprint7\\DataBase.csv или выбрать другой CSV";
            // 
            // toolStripButtonSave
            // 
            toolStripButtonSave.Name = "toolStripButtonSave";
            toolStripButtonSave.Size = new Size(93, 22);
            toolStripButtonSave.Text = "Сохранить CSV";
            toolStripButtonSave.ToolTipText = "Сохранить данные в CSV";
            // 
            // toolStripSeparatorActions1
            // 
            toolStripSeparatorActions1.Name = "toolStripSeparatorActions1";
            toolStripSeparatorActions1.Size = new Size(6, 25);
            // 
            // toolStripButtonAdd
            // 
            toolStripButtonAdd.Name = "toolStripButtonAdd";
            toolStripButtonAdd.Size = new Size(129, 22);
            toolStripButtonAdd.Text = "Добавить сотрудника";
            toolStripButtonAdd.ToolTipText = "Добавить новую запись";
            // 
            // toolStripButtonDelete
            // 
            toolStripButtonDelete.Name = "toolStripButtonDelete";
            toolStripButtonDelete.Size = new Size(121, 22);
            toolStripButtonDelete.Text = "Удалить сотрудника";
            toolStripButtonDelete.ToolTipText = "Удалить выбранную строку";
            // 
            // toolStripSeparatorActions2
            // 
            toolStripSeparatorActions2.Name = "toolStripSeparatorActions2";
            toolStripSeparatorActions2.Size = new Size(6, 25);
            // 
            // toolStripButtonGuide
            // 
            toolStripButtonGuide.Name = "toolStripButtonGuide";
            toolStripButtonGuide.Size = new Size(80, 22);
            toolStripButtonGuide.Text = "Руководство";
            // 
            // toolStripButtonAbout
            // 
            toolStripButtonAbout.Name = "toolStripButtonAbout";
            toolStripButtonAbout.Size = new Size(86, 22);
            toolStripButtonAbout.Text = "О программе";
            // 
            // flowLayoutPanelFilter
            // 
            flowLayoutPanelFilter.BackColor = Color.FromArgb(245, 247, 250);
            flowLayoutPanelFilter.Controls.Add(labelSearchTitle);
            flowLayoutPanelFilter.Controls.Add(textBoxSearchQuery);
            flowLayoutPanelFilter.Controls.Add(labelDepartmentTitle);
            flowLayoutPanelFilter.Controls.Add(comboBoxFilterDepartment);
            flowLayoutPanelFilter.Controls.Add(labelSortTitle);
            flowLayoutPanelFilter.Controls.Add(comboBoxSortField);
            flowLayoutPanelFilter.Controls.Add(checkBoxSortAscending);
            flowLayoutPanelFilter.Dock = DockStyle.Top;
            flowLayoutPanelFilter.Location = new Point(0, 49);
            flowLayoutPanelFilter.Name = "flowLayoutPanelFilter";
            flowLayoutPanelFilter.Padding = new Padding(8, 7, 8, 4);
            flowLayoutPanelFilter.Size = new Size(1060, 44);
            flowLayoutPanelFilter.TabIndex = 2;
            // 
            // labelSearchTitle
            // 
            labelSearchTitle.AutoSize = true;
            labelSearchTitle.Location = new Point(8, 12);
            labelSearchTitle.Margin = new Padding(0, 5, 4, 0);
            labelSearchTitle.Name = "labelSearchTitle";
            labelSearchTitle.Size = new Size(47, 17);
            labelSearchTitle.TabIndex = 0;
            labelSearchTitle.Text = "Поиск:";
            // 
            // textBoxSearchQuery
            // 
            textBoxSearchQuery.Location = new Point(62, 10);
            textBoxSearchQuery.Name = "textBoxSearchQuery";
            textBoxSearchQuery.Size = new Size(220, 24);
            textBoxSearchQuery.TabIndex = 1;
            toolTipHint.SetToolTip(textBoxSearchQuery, "Поиск по ФИО, должности, телефону или образованию");
            // 
            // labelDepartmentTitle
            // 
            labelDepartmentTitle.AutoSize = true;
            labelDepartmentTitle.Location = new Point(297, 12);
            labelDepartmentTitle.Margin = new Padding(12, 5, 4, 0);
            labelDepartmentTitle.Name = "labelDepartmentTitle";
            labelDepartmentTitle.Size = new Size(47, 17);
            labelDepartmentTitle.TabIndex = 2;
            labelDepartmentTitle.Text = "Отдел:";
            // 
            // comboBoxFilterDepartment
            // 
            comboBoxFilterDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilterDepartment.Location = new Point(351, 10);
            comboBoxFilterDepartment.Name = "comboBoxFilterDepartment";
            comboBoxFilterDepartment.Size = new Size(185, 25);
            comboBoxFilterDepartment.TabIndex = 3;
            toolTipHint.SetToolTip(comboBoxFilterDepartment, "Фильтр по подразделению");
            // 
            // labelSortTitle
            // 
            labelSortTitle.AutoSize = true;
            labelSortTitle.Location = new Point(551, 12);
            labelSortTitle.Margin = new Padding(12, 5, 4, 0);
            labelSortTitle.Name = "labelSortTitle";
            labelSortTitle.Size = new Size(83, 17);
            labelSortTitle.TabIndex = 4;
            labelSortTitle.Text = "Сортировка:";
            // 
            // comboBoxSortField
            // 
            comboBoxSortField.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortField.Items.AddRange(new object[] { "Фамилия", "Оклад", "Стаж", "Дата зачисления" });
            comboBoxSortField.Location = new Point(641, 10);
            comboBoxSortField.Name = "comboBoxSortField";
            comboBoxSortField.Size = new Size(155, 25);
            comboBoxSortField.TabIndex = 5;
            // 
            // checkBoxSortAscending
            // 
            checkBoxSortAscending.AutoSize = true;
            checkBoxSortAscending.Checked = true;
            checkBoxSortAscending.CheckState = CheckState.Checked;
            checkBoxSortAscending.Location = new Point(805, 11);
            checkBoxSortAscending.Margin = new Padding(6, 4, 0, 0);
            checkBoxSortAscending.Name = "checkBoxSortAscending";
            checkBoxSortAscending.Size = new Size(127, 21);
            checkBoxSortAscending.TabIndex = 6;
            checkBoxSortAscending.Text = "По возрастанию";
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabPageEmployees);
            tabControlMain.Controls.Add(tabPageFamily);
            tabControlMain.Controls.Add(tabPageDepartments);
            tabControlMain.Controls.Add(tabPageStatistics);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Location = new Point(0, 93);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(1060, 555);
            tabControlMain.TabIndex = 0;
            // 
            // tabPageEmployees
            // 
            tabPageEmployees.Controls.Add(dataGridViewEmployees);
            tabPageEmployees.Location = new Point(4, 26);
            tabPageEmployees.Name = "tabPageEmployees";
            tabPageEmployees.Size = new Size(1052, 525);
            tabPageEmployees.TabIndex = 0;
            tabPageEmployees.Text = "Сотрудники";
            // 
            // dataGridViewEmployees
            // 
            dataGridViewEmployees.AllowUserToAddRows = false;
            dataGridViewEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewEmployees.BackgroundColor = Color.White;
            dataGridViewEmployees.Dock = DockStyle.Fill;
            dataGridViewEmployees.Location = new Point(0, 0);
            dataGridViewEmployees.Name = "dataGridViewEmployees";
            dataGridViewEmployees.RowHeadersVisible = false;
            dataGridViewEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEmployees.Size = new Size(1052, 525);
            dataGridViewEmployees.TabIndex = 0;
            // 
            // tabPageFamily
            // 
            tabPageFamily.Controls.Add(dataGridViewFamily);
            tabPageFamily.Location = new Point(4, 24);
            tabPageFamily.Name = "tabPageFamily";
            tabPageFamily.Size = new Size(192, 72);
            tabPageFamily.TabIndex = 1;
            tabPageFamily.Text = "Члены семьи";
            // 
            // dataGridViewFamily
            // 
            dataGridViewFamily.AllowUserToAddRows = false;
            dataGridViewFamily.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewFamily.BackgroundColor = Color.White;
            dataGridViewFamily.Dock = DockStyle.Fill;
            dataGridViewFamily.Location = new Point(0, 0);
            dataGridViewFamily.Name = "dataGridViewFamily";
            dataGridViewFamily.ReadOnly = true;
            dataGridViewFamily.RowHeadersVisible = false;
            dataGridViewFamily.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewFamily.Size = new Size(192, 72);
            dataGridViewFamily.TabIndex = 0;
            // 
            // tabPageDepartments
            // 
            tabPageDepartments.Controls.Add(dataGridViewDepartments);
            tabPageDepartments.Location = new Point(4, 24);
            tabPageDepartments.Name = "tabPageDepartments";
            tabPageDepartments.Size = new Size(192, 72);
            tabPageDepartments.TabIndex = 2;
            tabPageDepartments.Text = "Подразделения";
            // 
            // dataGridViewDepartments
            // 
            dataGridViewDepartments.AllowUserToAddRows = false;
            dataGridViewDepartments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewDepartments.BackgroundColor = Color.White;
            dataGridViewDepartments.Dock = DockStyle.Fill;
            dataGridViewDepartments.Location = new Point(0, 0);
            dataGridViewDepartments.Name = "dataGridViewDepartments";
            dataGridViewDepartments.ReadOnly = true;
            dataGridViewDepartments.RowHeadersVisible = false;
            dataGridViewDepartments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDepartments.Size = new Size(192, 72);
            dataGridViewDepartments.TabIndex = 0;
            // 
            // tabPageStatistics
            // 
            tabPageStatistics.Controls.Add(panelChartSalary);
            tabPageStatistics.Location = new Point(4, 24);
            tabPageStatistics.Name = "tabPageStatistics";
            tabPageStatistics.Size = new Size(192, 72);
            tabPageStatistics.TabIndex = 3;
            tabPageStatistics.Text = "Статистика и график";
            // 
            // panelChartSalary
            // 
            panelChartSalary.BackColor = Color.White;
            panelChartSalary.Dock = DockStyle.Fill;
            panelChartSalary.Location = new Point(0, 0);
            panelChartSalary.Name = "panelChartSalary";
            panelChartSalary.Size = new Size(192, 72);
            panelChartSalary.TabIndex = 0;
            // 
            // labelStatsSummary
            // 
            labelStatsSummary.BackColor = Color.FromArgb(236, 240, 245);
            labelStatsSummary.Dock = DockStyle.Bottom;
            labelStatsSummary.Location = new Point(0, 648);
            labelStatsSummary.Name = "labelStatsSummary";
            labelStatsSummary.Padding = new Padding(10, 0, 10, 0);
            labelStatsSummary.Size = new Size(1060, 32);
            labelStatsSummary.TabIndex = 1;
            labelStatsSummary.Text = "Сотрудников: 0";
            labelStatsSummary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormMain
            // 
            ClientSize = new Size(1060, 680);
            Controls.Add(tabControlMain);
            Controls.Add(labelStatsSummary);
            Controls.Add(flowLayoutPanelFilter);
            Controls.Add(toolStripActions);
            Controls.Add(menuStripMain);
            Font = new Font("Segoe UI", 9.5F);
            MainMenuStrip = menuStripMain;
            MinimumSize = new Size(1060, 680);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Отдел кадров — Спринт 7 | Вариант 11 | Устюжанин А.А.";
            menuStripMain.ResumeLayout(false);
            menuStripMain.PerformLayout();
            toolStripActions.ResumeLayout(false);
            toolStripActions.PerformLayout();
            flowLayoutPanelFilter.ResumeLayout(false);
            flowLayoutPanelFilter.PerformLayout();
            tabControlMain.ResumeLayout(false);
            tabPageEmployees.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).EndInit();
            tabPageFamily.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewFamily).EndInit();
            tabPageDepartments.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewDepartments).EndInit();
            tabPageStatistics.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
