using System;
using System.Collections.Generic;
using System.Text;

namespace StudentEmploymentTracker.Models
{
    public class Employment
    {
        public int EmploymentId { get; set; }
        public int StudentId { get; set; }
        public int EmployerId { get; set; }
        public string EmploymentTypeName { get; set; } = ""; // вместо type_id
        public string Position { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string VerificationStatus { get; set; } = "";
    }
}
