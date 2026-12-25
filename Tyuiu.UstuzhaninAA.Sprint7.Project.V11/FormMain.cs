using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.UstuzhaninAA.Sprint7.Project.V11.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint7.Project.V11
{
    public partial class FormMain : Form
    {
        private const string DefaultFolder = @"D:\DataSprint7";

        private readonly DataService dataService = new DataService();
        private List<Employee> employees = new();
        private List<FamilyMember> family = new();
        private List<Department> departments = new();
        private string currentCsvPath = string.Empty;
        private bool isRefreshing;

        public FormMain()
        {
            InitializeComponent();
            comboBoxSortField.SelectedIndex = 0;
            BindEvents();
            RefreshView();
        }

        private void BindEvents()
        {
            toolStripMenuItemOpenCsv.Click += (_, _) => OpenCsvDialog();
            toolStripMenuItemSaveCsv.Click += (_, _) => SaveCsvDialog();
            toolStripMenuItemExit.Click += (_, _) => Close();
            toolStripMenuItemGuide.Click += (_, _) => ShowUserGuide();
            toolStripMenuItemAbout.Click += (_, _) => ShowAbout();

            toolStripButtonOpen.Click += (_, _) => OpenCsvDialog();
            toolStripButtonSave.Click += (_, _) => SaveCsvDialog();
            toolStripButtonAdd.Click += (_, _) => AddEmployee();
            toolStripButtonDelete.Click += (_, _) => DeleteSelectedEmployee();
            toolStripButtonGuide.Click += (_, _) => ShowUserGuide();
            toolStripButtonAbout.Click += (_, _) => ShowAbout();

            textBoxSearchQuery.TextChanged += (_, _) => RefreshView();
            comboBoxFilterDepartment.SelectedIndexChanged += ComboBoxFilterDepartment_SelectedIndexChanged;
            comboBoxSortField.SelectedIndexChanged += (_, _) => RefreshView();
            checkBoxSortAscending.CheckedChanged += (_, _) => RefreshView();

            dataGridViewEmployees.CellEndEdit += (_, _) => BeginInvoke((Action)RefreshView);
            dataGridViewEmployees.DataError += DataGridViewEmployees_DataError;

            panelChartSalary.Paint += PanelChartSalary_Paint;
            panelChartSalary.Resize += (_, _) => panelChartSalary.Invalidate();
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
                labelStatsSummary.Text = employees.Count == 0
                    ? "Файл не загружен — нажмите «Открыть CSV»"
                    : $"Файл: {currentCsvPath}  |  Сотрудников: {stats.Count}  |  Сумма: {stats.TotalSalary:N2} ₽  |  " +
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

        private void OpenCsvDialog()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Выберите файл базы данных CSV",
                Filter = "CSV файлы|*.csv|Все файлы|*.*",
                InitialDirectory = Directory.Exists(DefaultFolder) ? DefaultFolder : AppDomain.CurrentDomain.BaseDirectory,
                FileName = string.Empty
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                currentCsvPath = dialog.FileName;
                employees = dataService.LoadEmployees(currentCsvPath);
                family = new();

                var folder = Path.GetDirectoryName(currentCsvPath) ?? DefaultFolder;
                var familyPath = Path.Combine(folder, "family.csv");
                if (File.Exists(familyPath))
                {
                    family = dataService.LoadFamily(familyPath);
                }

                RefreshView();

                if (employees.Count == 0)
                {
                    MessageBox.Show(
                "Файл открыт, но подходящих строк не найдено. Проверьте разделитель ';' и количество столбцов (13).",
"Пустой результат",
MessageBoxButtons.OK,
MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                $"Не удалось загрузить файл: {ex.Message}",
                "Ошибка загрузки",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }
        private void SaveCsvDialog()
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Сохранить базу данных CSV",
                Filter = "CSV файлы|.csv|Все файлы|.*",
                InitialDirectory = Directory.Exists(DefaultFolder) ? DefaultFolder : AppDomain.CurrentDomain.BaseDirectory,
                FileName = string.IsNullOrEmpty(currentCsvPath) ? "DataBase.csv" : Path.GetFileName(currentCsvPath)
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;
            try
            {
                currentCsvPath = dialog.FileName;
                var folder = Path.GetDirectoryName(currentCsvPath) ?? DefaultFolder;
                Directory.CreateDirectory(folder);
                dataService.SaveEmployees(currentCsvPath, employees);
                dataService.SaveFamily(Path.Combine(folder, "family.csv"), family);
                dataService.SaveDepartments(Path.Combine(folder, "departments.csv"), departments);
                MessageBox.Show(
                $"Сохранено в {currentCsvPath}.",
                "Сохранение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                $"Не удалось сохранить файл: {ex.Message}",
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
            "1. Нажмите «Открыть CSV» (или «Файл → Открыть DataBase.csv») и выберите файл из D:\\DataSprint7.\n" +
            "2. Редактируйте ячейки прямо во вкладке «Сотрудники», используйте поиск, фильтр и сортировку.\n" +
            "3. Сохраняйте изменения через «Сохранить CSV».\n" +
            "4. Во вкладке «Статистика и график» строится гистограмма фонда оплаты труда.",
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