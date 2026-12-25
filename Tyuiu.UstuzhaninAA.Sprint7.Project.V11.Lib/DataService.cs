using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Tyuiu.UstuzhaninAA.Sprint7.Project.V11.Lib
{
    public class StatisticsResult
    {
        public int Count { get; set; }
        public decimal TotalSalary { get; set; }
        public decimal AverageSalary { get; set; }
        public decimal MinSalary { get; set; }
        public decimal MaxSalary { get; set; }
        public double AverageExperience { get; set; }
    }

    public class DataService
    {
        private const string Separator = ";";
        private static readonly Encoding Utf8Bom = new UTF8Encoding(true);
        private static readonly string[] DateFormats = { "dd.MM.yyyy", "yyyy-MM-dd" };

        private static DateTime ParseDate(string raw)
        {
            return DateTime.ParseExact(raw.Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None);
        }

        private static string CleanField(string value)
        {
            return (value ?? string.Empty).Replace(";", ",").Replace("\r", " ").Replace("\n", " ").Trim();
        }

        public void SaveEmployees(string filePath, IEnumerable<Employee> employees)
        {
            var lines = new List<string>
            {
                "Id;LastName;FirstName;MiddleName;Address;Phone;BirthDate;Position;HireDate;ExperienceYears;Education;Salary;DepartmentName"
            };

            foreach (var e in employees)
            {
                lines.Add(string.Join(Separator,
                    e.Id,
                    CleanField(e.LastName),
                    CleanField(e.FirstName),
                    CleanField(e.MiddleName),
                    CleanField(e.Address),
                    CleanField(e.Phone),
                    e.BirthDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                    CleanField(e.Position),
                    e.HireDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                    e.ExperienceYears.ToString(CultureInfo.InvariantCulture),
                    CleanField(e.Education),
                    e.Salary.ToString(CultureInfo.InvariantCulture),
                    CleanField(e.DepartmentName)));
            }

            File.WriteAllLines(filePath, lines, Utf8Bom);
        }

        public List<Employee> LoadEmployees(string filePath)
        {
            var result = new List<Employee>();
            if (!File.Exists(filePath)) return result;

            foreach (var line in File.ReadAllLines(filePath, Utf8Bom).Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split(';');
                if (p.Length < 13) continue;

                result.Add(new Employee
                {
                    Id = int.Parse(p[0].Trim(), CultureInfo.InvariantCulture),
                    LastName = p[1].Trim(),
                    FirstName = p[2].Trim(),
                    MiddleName = p[3].Trim(),
                    Address = p[4].Trim(),
                    Phone = p[5].Trim(),
                    BirthDate = ParseDate(p[6]),
                    Position = p[7].Trim(),
                    HireDate = ParseDate(p[8]),
                    ExperienceYears = int.Parse(p[9].Trim(), CultureInfo.InvariantCulture),
                    Education = p[10].Trim(),
                    Salary = decimal.Parse(p[11].Trim().Replace(" ", "").Replace(",", "."), CultureInfo.InvariantCulture),
                    DepartmentName = p[12].Trim()
                });
            }

            return result;
        }

        public void SaveFamily(string filePath, IEnumerable<FamilyMember> members)
        {
            var lines = new List<string> { "Id;EmployeeId;LastName;FirstName;MiddleName;BirthDate" };
            foreach (var m in members)
            {
                lines.Add(string.Join(Separator,
                    m.Id,
                    m.EmployeeId,
                    CleanField(m.LastName),
                    CleanField(m.FirstName),
                    CleanField(m.MiddleName),
                    m.BirthDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)));
            }
            File.WriteAllLines(filePath, lines, Utf8Bom);
        }

        public List<FamilyMember> LoadFamily(string filePath)
        {
            var result = new List<FamilyMember>();
            if (!File.Exists(filePath)) return result;

            foreach (var line in File.ReadAllLines(filePath, Utf8Bom).Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split(';');
                if (p.Length < 6) continue;

                result.Add(new FamilyMember
                {
                    Id = int.Parse(p[0].Trim(), CultureInfo.InvariantCulture),
                    EmployeeId = int.Parse(p[1].Trim(), CultureInfo.InvariantCulture),
                    LastName = p[2].Trim(),
                    FirstName = p[3].Trim(),
                    MiddleName = p[4].Trim(),
                    BirthDate = ParseDate(p[5])
                });
            }
            return result;
        }

        public void SaveDepartments(string filePath, IEnumerable<Department> departments)
        {
            var lines = new List<string> { "Id;Name;StaffCount;MonthlyPayroll;YearlyPayroll" };
            foreach (var d in departments)
            {
                lines.Add(string.Join(Separator,
                    d.Id,
                    CleanField(d.Name),
                    d.StaffCount.ToString(CultureInfo.InvariantCulture),
                    d.MonthlyPayroll.ToString(CultureInfo.InvariantCulture),
                    d.YearlyPayroll.ToString(CultureInfo.InvariantCulture)));
            }
            File.WriteAllLines(filePath, lines, Utf8Bom);
        }

        public List<Department> LoadDepartments(string filePath)
        {
            var result = new List<Department>();
            if (!File.Exists(filePath)) return result;

            foreach (var line in File.ReadAllLines(filePath, Utf8Bom).Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split(';');
                if (p.Length < 4) continue;

                result.Add(new Department
                {
                    Id = int.Parse(p[0].Trim(), CultureInfo.InvariantCulture),
                    Name = p[1].Trim(),
                    StaffCount = int.Parse(p[2].Trim(), CultureInfo.InvariantCulture),
                    MonthlyPayroll = decimal.Parse(p[3].Trim().Replace(" ", "").Replace(",", "."), CultureInfo.InvariantCulture)
                });
            }
            return result;
        }

        public List<Employee> SearchAndFilter(
            IEnumerable<Employee> employees,
            string query,
            string departmentFilter)
        {
            var q = (query ?? string.Empty).Trim();
            var dept = (departmentFilter ?? string.Empty).Trim();

            return employees.Where(e =>
                (string.IsNullOrEmpty(dept) || dept == "Все подразделения" ||
                 string.Equals(e.DepartmentName, dept, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(q) ||
                 e.FullName.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 e.Position.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 e.Phone.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 e.Education.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0))
                .ToList();
        }

        public List<Employee> SortEmployees(
            IEnumerable<Employee> employees,
            string sortField,
            bool ascending)
        {
            IEnumerable<Employee> ordered = sortField switch
            {
                "Оклад" => ascending ? employees.OrderBy(e => e.Salary) : employees.OrderByDescending(e => e.Salary),
                "Стаж" => ascending ? employees.OrderBy(e => e.ExperienceYears) : employees.OrderByDescending(e => e.ExperienceYears),
                "Дата зачисления" => ascending ? employees.OrderBy(e => e.HireDate) : employees.OrderByDescending(e => e.HireDate),
                _ => ascending ? employees.OrderBy(e => e.LastName) : employees.OrderByDescending(e => e.LastName)
            };
            return ordered.ToList();
        }

        public StatisticsResult CalculateStatistics(IEnumerable<Employee> employees)
        {
            var list = employees.ToList();
            if (list.Count == 0) return new StatisticsResult();

            return new StatisticsResult
            {
                Count = list.Count,
                TotalSalary = list.Sum(e => e.Salary),
                AverageSalary = Math.Round(list.Average(e => e.Salary), 2),
                MinSalary = list.Min(e => e.Salary),
                MaxSalary = list.Max(e => e.Salary),
                AverageExperience = Math.Round(list.Average(e => e.ExperienceYears), 1)
            };
        }
    }
}
