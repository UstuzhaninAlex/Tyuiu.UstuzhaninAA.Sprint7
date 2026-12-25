using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using Tyuiu.UstuzhaninAA.Sprint7.Project.V11.Lib;

namespace Tyuiu.UstuzhaninAA.Sprint7.Project.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveAndLoadEmployees()
        {
            var ds = new DataService();
            var tempPath = Path.Combine(Path.GetTempPath(), $"employees_{Guid.NewGuid():N}.csv");
            var source = new List<Employee>
            {
                new Employee
                {
                    Id = 1,
                    LastName = "Иванов",
                    FirstName = "Пётр",
                    MiddleName = "Сергеевич",
                    Address = "г. Тюмень, ул. Республики, 10",
                    Phone = "+7-900-111-22-33",
                    BirthDate = new DateTime(1992, 5, 14),
                    Position = "Инженер",
                    HireDate = new DateTime(2020, 9, 1),
                    ExperienceYears = 6,
                    Education = "Высшее",
                    Salary = 85000m,
                    DepartmentName = "ИТ-отдел"
                }
            };

            try
            {
                ds.SaveEmployees(tempPath, source);
                var loaded = ds.LoadEmployees(tempPath);

                Assert.HasCount(1, loaded);

                Assert.AreEqual("Иванов", loaded[0].LastName);
                Assert.AreEqual(85000m, loaded[0].Salary);
            }
            finally
            {
                if (File.Exists(tempPath)) File.Delete(tempPath);
            }
        }

        [TestMethod]
        public void ValidCalculateStatisticsAndFilter()
        {
            var ds = new DataService();
            var items = new List<Employee>
            {
                new Employee { Id = 1, LastName = "Петров", DepartmentName = "ИТ", Salary = 60000m, ExperienceYears = 2 },
                new Employee { Id = 2, LastName = "Сидоров", DepartmentName = "ИТ", Salary = 100000m, ExperienceYears = 8 },
                new Employee { Id = 3, LastName = "Орлова", DepartmentName = "Кадры", Salary = 80000m, ExperienceYears = 5 }
            };

            var stats = ds.CalculateStatistics(items);
            Assert.AreEqual(3, stats.Count);
            Assert.AreEqual(240000m, stats.TotalSalary);
            Assert.AreEqual(80000m, stats.AverageSalary);
            Assert.AreEqual(60000m, stats.MinSalary);
            Assert.AreEqual(100000m, stats.MaxSalary);
            Assert.AreEqual(5.0, stats.AverageExperience);

            var filtered = ds.SearchAndFilter(items, "", "ИТ");
            Assert.HasCount(2, filtered);

        }
    }
}
