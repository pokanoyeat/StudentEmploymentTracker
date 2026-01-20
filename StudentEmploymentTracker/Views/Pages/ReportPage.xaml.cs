using System;
using System.Collections.Generic;
using System.Windows.Controls;
using StudentEmploymentTracker.Services;

using System.Windows.Controls;
using StudentEmploymentTracker;

namespace StudentEmploymentTracker.Pages
{
    public partial class ReportPage : Page
    {
        public ReportPage()
        {
            InitializeComponent();
        }

        private void ShowReport_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            var reportWindow = new ReportWindow();
            reportWindow.ShowDialog();
        }
    }
}