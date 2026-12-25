using System;

namespace Tyuiu.UstuzhaninAA.Sprint7.Project.V11.Lib
{
    public class Employee
    {
        public int Id { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; } = new DateTime(1990, 1, 1);
        public string Position { get; set; } = string.Empty;
        public DateTime HireDate { get; set; } = DateTime.Today;
        public int ExperienceYears { get; set; }
        public string Education { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public string DepartmentName { get; set; } = string.Empty;

        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
    }
}
