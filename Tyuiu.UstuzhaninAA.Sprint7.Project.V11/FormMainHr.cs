using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.UstuzhaninAA.Sprint7.Project.V11.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint7.Project.V11
{
    public class FormMainHr : Form
    {
        private readonly DataService dataService = new DataService();
        private List<Employee> employees = new List<Employee>();
        private List<FamilyMember> family = new List<FamilyMember>();
        private List<Department> departments = new List<Department>();
        private string currentFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        private bool isRefreshing;

        private MenuStrip menuStripMain = null!;
        private ToolStrip toolStripActions = null!;
        private ToolTip toolTipHint = null!;
        private TextBox textBoxSearchQuery = null!;
        private ComboBox comboBoxFilterDepartment = null!;
        private ComboBox comboBoxSortField = null!;
        private CheckBox checkBoxSortAscending = null!;
        private DataGridView dataGridViewEmployees = null!;
        private DataGridView dataGridViewFamily = null!;
        private DataGridView dataGridViewDepartments = null!;
        private Label labelStatsSummary = null!;
        private Panel panelChartSalary = null!;

        public FormMainHr()
        {
            InitializeLayout();
            SeedDefaultData();
            RefreshView();
        }

        private void InitializeLayout()
        {
            Text = "Отдел кадров — Спринт 7 | Вариант 11 | Устюжанин А.А.";
            MinimumSize = new Size(1060, 680);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            toolTipHint = new ToolTip();

            menuStripMain = new MenuStrip { Name = "menuStripMain" };

            var menuFile = new ToolStripMenuItem("Файл") { Name = "toolStripMenuItemFile" };
            menuFile.DropDownItems.Add("Открыть папку CSV", null, (_, _) => LoadFromFolderDialog());
            menuFile.DropDownItems.Add("Сохранить CSV", null, (_, _) => SaveToFolderDialog());
            menuFile.DropDownItems.Add(new ToolStripSeparator());
            menuFile.DropDownItems.Add("Выход", null, (_, _) => Close());

            var menuHelp = new ToolStripMenuItem("Справка") { Name = "toolStripMenuItemHelp" };
            menuHelp.DropDownItems.Add("Руководство пользователя", null, (_, _) => ShowUserGuide());
            menuHelp.DropDownItems.Add("О программе", null, (_, _) => ShowAbout());

            menuStripMain.Items.Add(menuFile);
            menuStripMain.Items.Add(menuHelp);
            MainMenuStrip = menuStripMain;

            toolStripActions = new ToolStrip
            {
                Name = "toolStripActions",
                GripStyle = ToolStripGripStyle.Hidden
            };
            toolStripActions.Items.Add(new ToolStripButton("Открыть CSV", null, (_, _) => LoadFromFolderDialog())
            {
                ToolTipText = "Загрузить employees.csv и family.csv из выбранной папки"
            });
            toolStripActions.Items.Add(new ToolStripButton("Сохранить CSV", null, (_, _) => SaveToFolderDialog())
            {
                ToolTipText = "Сохранить employees.csv, family.csv и departments.csv"
            });
            toolStripActions.Items.Add(new ToolStripSeparator());
            toolStripActions.Items.Add(new ToolStripButton("Добавить сотрудника", null, (_, _) => AddEmployee())
            {
                ToolTipText = "Добавить новую строку сотрудника"
            });
            toolStripActions.Items.Add(new ToolStripButton("Удалить сотрудника", null, (_, _) => DeleteSelectedEmployee())
            {
                ToolTipText = "Удалить выбранного сотрудника и связанные записи семьи"
            });
            toolStripActions.Items.Add(new ToolStripSeparator());
            toolStripActions.Items.Add(new ToolStripButton("Руководство", null, (_, _) => ShowUserGuide())
            {
                ToolTipText = "Открыть краткую инструкцию"
            });
            toolStripActions.Items.Add(new ToolStripButton("О программе", null, (_, _) => ShowAbout())
            {
                ToolTipText = "Сведения о приложении"
            });

            var panelFilter = new FlowLayoutPanel
            {
                Name = "flowLayoutPanelFilter",
                Dock = DockStyle.Top,
                Height = 44,
                Padding = new Padding(8, 7, 8, 4),
                BackColor = Color.FromArgb(245, 247, 250)
            };

            textBoxSearchQuery = new TextBox
            {
                Name = "textBoxSearchQuery",
                Width = 220
            };
            textBoxSearchQuery.TextChanged += (_, _) => RefreshView();
            toolTipHint.SetToolTip(textBoxSearchQuery, "Поиск по ФИО, должности, телефону или образованию");

            comboBoxFilterDepartment = new ComboBox
            {
                Name = "comboBoxFilterDepartment",
                Width = 185,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboBoxFilterDepartment.SelectedIndexChanged += ComboBoxFilterDepartment_SelectedIndexChanged;
            toolTipHint.SetToolTip(comboBoxFilterDepartment, "Фильтр по подразделению");

            comboBoxSortField = new ComboBox
            {
                Name = "comboBoxSortField",
                Width = 155,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboBoxSortField.Items.AddRange(new object[] { "Фамилия", "Оклад", "Стаж", "Дата зачисления" });
            comboBoxSortField.SelectedIndex = 0;
            comboBoxSortField.SelectedIndexChanged += (_, _) => RefreshView();
            toolTipHint.SetToolTip(comboBoxSortField, "Поле сортировки списка сотрудников");

            checkBoxSortAscending = new CheckBox
            {
                Name = "checkBoxSortAscending",
                Text = "По возрастанию",
                Checked = true,
                AutoSize = true,
                Margin = new Padding(6, 4, 0, 0)
            };
            checkBoxSortAscending.CheckedChanged += (_, _) => RefreshView();

            panelFilter.Controls.Add(new Label
            {
                Name = "labelSearchTitle",
                Text = "Поиск:",
                AutoSize = true,
                Margin = new Padding(0, 5, 4, 0)
            });
            panelFilter.Controls.Add(textBoxSearchQuery);
            panelFilter.Controls.Add(new Label
            {
                Name = "labelDepartmentTitle",
                Text = "Отдел:",
                AutoSize = true,
                Margin = new Padding(12, 5, 4, 0)
            });
            panelFilter.Controls.Add(comboBoxFilterDepartment);
            panelFilter.Controls.Add(new Label
            {
                Name = "labelSortTitle",
                Text = "Сортировка:",
                AutoSize = true,
                Margin = new Padding(12, 5, 4, 0)
            });
            panelFilter.Controls.Add(comboBoxSortField);
            panelFilter.Controls.Add(checkBoxSortAscending);

            var tabControlMain = new TabControl
            {
                Name = "tabControlMain",
                Dock = DockStyle.Fill
            };

            var tabEmployees = new TabPage("Сотрудники") { Name = "tabPageEmployees" };
            dataGridViewEmployees = CreateGrid("dataGridViewEmployees", false);
            dataGridViewEmployees.CellEndEdit += (_, _) => BeginInvoke((Action)RefreshView);
            dataGridViewEmployees.DataError += DataGridViewEmployees_DataError;
            tabEmployees.Controls.Add(dataGridViewEmployees);

            var tabFamily = new TabPage("Члены семьи") { Name = "tabPageFamily" };
            dataGridViewFamily = CreateGrid("dataGridViewFamily", true);
            tabFamily.Controls.Add(dataGridViewFamily);

            var tabDepartments = new TabPage("Подразделения") { Name = "tabPageDepartments" };
            dataGridViewDepartments = CreateGrid("dataGridViewDepartments", true);
            tabDepartments.Controls.Add(dataGridViewDepartments);

            var tabChart = new TabPage("Статистика и график") { Name = "tabPageStatistics" };
            panelChartSalary = new Panel
            {
                Name = "panelChartSalary",
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            panelChartSalary.Paint += PanelChartSalary_Paint;
            panelChartSalary.Resize += (_, _) => panelChartSalary.Invalidate();
            tabChart.Controls.Add(panelChartSalary);

            tabControlMain.TabPages.AddRange(new[] { tabEmployees, tabFamily, tabDepartments, tabChart });

            labelStatsSummary = new Label
            {
                Name = "labelStatsSummary",
                Dock = DockStyle.Bottom,
                Height = 32,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 10, 0),
                BackColor = Color.FromArgb(236, 240, 245)
            };

            Controls.Add(tabControlMain);
            Controls.Add(labelStatsSummary);
            Controls.Add(panelFilter);
            Controls.Add(toolStripActions);
            Controls.Add(menuStripMain);
        }

        private static DataGridView CreateGrid(string name, bool readOnly)
        {
            return new DataGridView
            {
                Name = name,
                Dock = DockStyle.Fill,
                ReadOnly = readOnly,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                RowHeadersVisible = false
            };
        }

        private void SeedDefaultData()
        {
            employees = new()

{
new Employee
{
Id = 1,
LastName = "Смирнов",
FirstName = "Алексей",
MiddleName = "Игоревич",
Address = "г. Тюмень, ул. Ленина, 25",
Phone = "+7-912-100-10-01",
BirthDate = new DateTime(1990, 3, 12),
Position = "Ведущий разработчик",
HireDate = new DateTime(2019, 4, 1),
ExperienceYears = 7,
Education = "Высшее",
Salary = 125000m,
DepartmentName = "ИТ-отдел"
},
new Employee
{
Id = 2,
LastName = "Кузнецова",
FirstName = "Мария",
MiddleName = "Олеговна",
Address = "г. Тюмень, ул. Мельникайте, 84",
Phone = "+7-912-200-20-02",
BirthDate = new DateTime(1994, 11, 5),
Position = "Специалист по кадрам",
HireDate = new DateTime(2021, 8, 16),
ExperienceYears = 5,
Education = "Высшее",
Salary = 78000m,
DepartmentName = "Отдел кадров"
},
new Employee
{
Id = 3,
LastName = "Волков",
FirstName = "Дмитрий",
MiddleName = "Павлович",
Address = "г. Тюмень, ул. Пермякова, 41",
Phone = "+7-912-300-30-03",
BirthDate = new DateTime(1988, 7, 22),
Position = "Бухгалтер",
HireDate = new DateTime(2017, 2, 10),
ExperienceYears = 9,
Education = "Высшее",
Salary = 92000m,
DepartmentName = "Бухгалтерия"
}
};
            family = new()

{
new FamilyMember
{
Id = 1,
EmployeeId = 1,
LastName = "Смирнова",
FirstName = "Анна",
MiddleName = "Алексеевна",
BirthDate = new DateTime(2018, 6, 3)
},
new FamilyMember
{
Id = 2,
EmployeeId = 3,
LastName = "Волков",
FirstName = "Артём",
MiddleName = "Дмитриевич",
BirthDate = new DateTime(2016, 1, 19)
}
};
        }
        private void RebuildDepartments()
        {
            departments = employees
            .GroupBy(e => string.IsNullOrWhiteSpace(e.DepartmentName) ? "Без отдела" : e.DepartmentName.Trim())
            .Select((g, i) => new Department
            {
                Id = i + 1,
                Name = g.Key,
                StaffCount = g.Count(),
                MonthlyPayroll = g.Sum(x => x.Salary)
            })
            .OrderBy(d => d.Name)
            .ToList();
            var selected = comboBoxFilterDepartment.SelectedItem?.ToString() ?? "Все подразделения";
            comboBoxFilterDepartment.SelectedIndexChanged -= ComboBoxFilterDepartment_SelectedIndexChanged;
            try
            {
                comboBoxFilterDepartment.Items.Clear();
                comboBoxFilterDepartment.Items.Add("Все подразделения");
                foreach (var d in departments)
                {
                    comboBoxFilterDepartment.Items.Add(d.Name);
                }
                comboBoxFilterDepartment.SelectedItem = comboBoxFilterDepartment.Items.Contains(selected)
                ? selected
                : "Все подразделения";
            }
            finally
            {
                comboBoxFilterDepartment.SelectedIndexChanged += ComboBoxFilterDepartment_SelectedIndexChanged;
            }
        }
        private void ComboBoxFilterDepartment_SelectedIndexChanged(object? sender, EventArgs e)
        {
            RefreshView();
        }
        private void RefreshView()
        {
            if (isRefreshing) return;
            isRefreshing = true;
            try
            {
                RebuildDepartments();
                var filtered = dataService.SearchAndFilter(
                employees,
                textBoxSearchQuery.Text,
                comboBoxFilterDepartment.SelectedItem?.ToString() ?? string.Empty);
                var sorted = dataService.SortEmployees(
                filtered,
                comboBoxSortField.SelectedItem?.ToString() ?? "Фамилия",
                checkBoxSortAscending.Checked);
                dataGridViewEmployees.DataSource = null;
                dataGridViewEmployees.DataSource = sorted;
                SetEmployeeHeaders();
                dataGridViewFamily.DataSource = null;
                dataGridViewFamily.DataSource = family.Select(m => new
                {
                    Код = m.Id,
                    КодСотрудника = m.EmployeeId,
                    Фамилия = m.LastName,
                    Имя = m.FirstName,
                    Отчество = m.MiddleName,
                    ДатаРождения = m.BirthDate.ToString("dd.MM.yyyy")
                }).ToList();
                dataGridViewDepartments.DataSource = null;
                dataGridViewDepartments.DataSource = departments.Select(d => new
                {
                    Код = d.Id,
                    Подразделение = d.Name,
                    ШтатныхЕдиниц = d.StaffCount,
                    ФондМесяц = d.MonthlyPayroll,
                    ФондГод = d.YearlyPayroll
                }).ToList();
                var stats = dataService.CalculateStatistics(sorted);
                labelStatsSummary.Text =
                $"Сотрудников: {stats.Count}  |  Сумма окладов: {stats.TotalSalary:N2} ₽  |  " +
                $"Средний: {stats.AverageSalary:N2} ₽  |  Мин.: {stats.MinSalary:N2} ₽  |  " +
                $"Макс.: {stats.MaxSalary:N2} ₽  |  Средний стаж: {stats.AverageExperience:N1} лет";
                panelChartSalary.Invalidate();
            }
            finally
            {
                isRefreshing = false;
            }
        }
        private void SetEmployeeHeaders()
        {
            var headers = new Dictionary<string, string>
            {
                [nameof(Employee.Id)] = "Код",
                [nameof(Employee.LastName)] = "Фамилия",
                [nameof(Employee.FirstName)] = "Имя",
                [nameof(Employee.MiddleName)] = "Отчество",
                [nameof(Employee.Address)] = "Адрес",
                [nameof(Employee.Phone)] = "Телефон",
                [nameof(Employee.BirthDate)] = "Дата рождения",
                [nameof(Employee.Position)] = "Должность",
                [nameof(Employee.HireDate)] = "Дата зачисления",
                [nameof(Employee.ExperienceYears)] = "Стаж (лет)",
                [nameof(Employee.Education)] = "Образование",
                [nameof(Employee.Salary)] = "Оклад (₽)",
                [nameof(Employee.DepartmentName)] = "Подразделение"
            };
            foreach (var pair in headers)
            {
                var col = dataGridViewEmployees.Columns[pair.Key];
                if (col != null)
                {
                    col.HeaderText = pair.Value;
                }
            }
            var fullNameCol = dataGridViewEmployees.Columns[nameof(Employee.FullName)];
            if (fullNameCol != null)
            {
                fullNameCol.Visible = false;
            }
        }
        private static void DataGridViewEmployees_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show(
            "Проверьте формат введённого значения (число или дата).",
            "Ошибка ввода",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
            e.ThrowException = false;
        }
        private void AddEmployee()
        {
            var nextId = employees.Count == 0 ? 1 : employees.Max(e => e.Id) + 1;
            employees.Add(new Employee
            {
                Id = nextId,
                LastName = "Новый",
                FirstName = "Сотрудник",
                MiddleName = string.Empty,
                Position = "Специалист",
                Education = "Высшее",
                DepartmentName = "ИТ-отдел",
                Salary = 70000m,
                ExperienceYears = 1
            });
            RefreshView();
        }
        private void DeleteSelectedEmployee()
        {
            if (dataGridViewEmployees.CurrentRow?.DataBoundItem is Employee selected)
            {
                employees.Remove(selected);
                family.RemoveAll(m => m.EmployeeId == selected.Id);
                RefreshView();
            }
        }
        private void LoadFromFolderDialog()
        {
            using var dialog = new FolderBrowserDialog { SelectedPath = currentFolder };
            if (dialog.ShowDialog() != DialogResult.OK) return;
            try
            {
                currentFolder = dialog.SelectedPath;
                employees = dataService.LoadEmployees(Path.Combine(currentFolder, "employees.csv"));
                family = dataService.LoadFamily(Path.Combine(currentFolder, "family.csv"));
                RefreshView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                $"Не удалось загрузить CSV-файлы: {ex.Message}",
                "Ошибка загрузки",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }
        private void SaveToFolderDialog()
        {
            using var dialog = new FolderBrowserDialog { SelectedPath = currentFolder };
            if (dialog.ShowDialog() != DialogResult.OK) return;
            try
            {
                currentFolder = dialog.SelectedPath;
                Directory.CreateDirectory(currentFolder);
                dataService.SaveEmployees(Path.Combine(currentFolder, "employees.csv"), employees);
                dataService.SaveFamily(Path.Combine(currentFolder, "family.csv"), family);
                dataService.SaveDepartments(Path.Combine(currentFolder, "departments.csv"), departments);
                MessageBox.Show(
                "Файлы employees.csv, family.csv и departments.csv сохранены.",
                "Сохранение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                $"Не удалось сохранить CSV-файлы: {ex.Message}",
                "Ошибка сохранения",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }
        private void PanelChartSalary_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.White);
            if (departments.Count == 0) return;
            var maxPayroll = departments.Max(d => d.MonthlyPayroll);
            if (maxPayroll <= 0) return;
            int margin = 50;
            int chartWidth = Math.Max(100, panelChartSalary.ClientSize.Width - margin * 2);
            int chartHeight = Math.Max(100, panelChartSalary.ClientSize.Height - margin * 2 - 20);
            int slot = chartWidth / departments.Count;
            int barWidth = Math.Max(28, slot - 30);
            using var titleFont = new Font("Segoe UI", 11f, FontStyle.Bold);
            using var barBrush = new SolidBrush(Color.FromArgb(46, 117, 182));
            g.DrawString("Месячный фонд оплаты труда по подразделениям (₽)", titleFont, Brushes.Black, margin, 14);
            for (int i = 0; i < departments.Count; i++)
            {
                var d = departments[i];
                int h = (int)(chartHeight * (d.MonthlyPayroll / maxPayroll));
                int x = margin + i * slot + (slot - barWidth) / 2;
                int y = margin + 20 + (chartHeight - h);
                g.FillRectangle(barBrush, x, y, barWidth, h);
                g.DrawString($"{d.MonthlyPayroll:N0} ₽", Font, Brushes.Black, x, Math.Max(34, y - 20));
                g.DrawString(d.Name, Font, Brushes.Black, x, margin + 26 + chartHeight);
            }
        }
        private static void ShowUserGuide()
        {
            MessageBox.Show(
            "1. Редактируйте ячейки прямо во вкладке «Сотрудники».\n" +
            "2. Используйте строку поиска, фильтр по отделу и сортировку сверху.\n" +
            "3. Сохраняйте и загружайте данные через «Файл» или панель инструментов (employees.csv, family.csv, departments.csv).\n" +
            "4. Во вкладке «Статистика и график» отображается гистограмма фонда оплаты труда.",
            "Руководство пользователя",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        }
        private static void ShowAbout()
        {
            MessageBox.Show(
            "Tyuiu.UstuzhaninAA.Sprint7.Project.V11\nПредметная область: Отдел кадров\nАвтор: Устюжанин А.А.",
            "О программе",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        }
    }
}