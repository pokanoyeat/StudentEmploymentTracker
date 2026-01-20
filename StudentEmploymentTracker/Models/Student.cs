using System;
using System.Collections.Generic;
using System.Text;

namespace StudentEmploymentTracker.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string GroupName { get; set; } = "";
        public string Specialty { get; set; } = ""; // или SpecialtyId → но для stub проще строка
        public string Phone { get; set; } = "";
        public DateTime BirthDate { get; set; }
        public string LastName { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string Patronymic { get; set; } = "";
    }
}
