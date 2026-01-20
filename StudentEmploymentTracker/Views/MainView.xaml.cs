using StudentEmploymentTracker.Pages;
using StudentEmploymentTracker.Views.Pages;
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

namespace StudentEmploymentTracker.Views
{
    public partial class MainView : Window
    {
        private readonly string _role;
        private readonly Dictionary<string, Type> _pageMap = new();

        public MainView(string role)
        {
            InitializeComponent();
            _role = role;
            Title += $" ({_role})";

            // Определяем доступные страницы по роли
            switch (_role)
            {
                case "admin":
                    _pageMap.Add("Анкеты", typeof(SpecialistPage));
                    _pageMap.Add("Отчёты", typeof(ReportPage));
                    _pageMap.Add("Пользователи", typeof(AdminPage));
                    break;
                case "specialist":
                    _pageMap.Add("Анкеты", typeof(SpecialistPage));
                    _pageMap.Add("Отчёты", typeof(ReportPage));
                    break;
                case "student":
                    _pageMap.Add("Моя анкета", typeof(StudentPage));
                    break;
            }

            // Заполняем меню
            foreach (var item in _pageMap.Keys)
                MenuList.Items.Add(item);

            if (MenuList.Items.Count > 0)
                MenuList.SelectedIndex = 0; // Открываем первую страницу
        }

        private void MenuList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MenuList.SelectedItem is string pageName)
            {
                if (pageName == "Анкеты")
                {
                    var page = new SpecialistPage(_role);
                    MainFrame.Navigate(page);
                }
                else if (pageName == "Отчёты")
                {
                    var page = new ReportPage();
                    MainFrame.Navigate(page);
                }
                else if (pageName == "Пользователи")
                {
                    var page = new AdminPage();
                    MainFrame.Navigate(page);
                }
            }
        }
    }
}
