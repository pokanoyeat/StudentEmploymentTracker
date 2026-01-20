using StudentEmploymentTracker.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace StudentEmploymentTracker
{
    public partial class ReportWindow : Window
    {
        public ReportWindow()
        {
            InitializeComponent();

            var reports = StubDataService.GetReports();
            var displayList = new List<dynamic>();

            foreach (var r in reports)
            {
                double rate = r.TotalStudents > 0 ? (double)r.EmployedStudents / r.TotalStudents * 100 : 0;
                displayList.Add(new
                {
                    r.Period,
                    r.SpecialtyName,
                    r.TotalStudents,
                    r.EmployedStudents,
                    EmploymentRate = rate
                });
            }

            ReportTable.ItemsSource = displayList;
        }
    }
}
