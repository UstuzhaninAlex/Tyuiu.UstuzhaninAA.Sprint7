namespace Tyuiu.UstuzhaninAA.Sprint7.Project.V11.Lib
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int StaffCount { get; set; }
        public decimal MonthlyPayroll { get; set; }
        public decimal YearlyPayroll => MonthlyPayroll * 12m;
    }
}
