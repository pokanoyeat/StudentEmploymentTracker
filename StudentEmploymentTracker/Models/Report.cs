using System;
using System.Collections.Generic;
using System.Text;

namespace StudentEmploymentTracker.Models
{
    public class Report
    {
        public string Period { get; set; }
        public int SpecialtyId { get; set; }
        public string SpecialtyName { get; set; }
        public int TotalStudents { get; set; }
        public int EmployedStudents { get; set; }
        public double EmploymentRate => TotalStudents > 0 ? (double)EmployedStudents / TotalStudents * 100 : 0;
    }
}
