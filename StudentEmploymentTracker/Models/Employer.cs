using System;
using System.Collections.Generic;
using System.Text;

namespace StudentEmploymentTracker.Models
{
    public class Employer
    {
        public int EmployerId { get; set; }
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public string Phone { get; set; } = "";
        public string ContactPerson { get; set; } = "";
    }
}
