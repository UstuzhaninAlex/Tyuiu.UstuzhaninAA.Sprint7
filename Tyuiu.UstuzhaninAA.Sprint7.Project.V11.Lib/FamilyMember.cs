using System;

namespace Tyuiu.UstuzhaninAA.Sprint7.Project.V11.Lib
{
    public class FamilyMember
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; } = new DateTime(2015, 1, 1);
    }
}
