using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using StudentEmploymentTracker.Services;
using StudentEmploymentTracker.Models;

namespace StudentEmploymentTracker.Pages
{
    public partial class SpecialistPage : Page
    {
        private List<dynamic> _allItems;
        private string _userRole;

        public SpecialistPage(string role)
        {
            InitializeComponent();
            _userRole = role;

            // Показываем кнопки только админу
            AddButton.Visibility = role == "admin" ? Visibility.Visible : Visibility.Collapsed;
            DeleteButton.Visibility = role == "admin" ? Visibility.Visible : Visibility.Collapsed;

            LoadData();
            ApplyFilter();
        }

        private void LoadData()
        {
            var qList = StubDataService.GetQuestionnaires();
            var students = StubDataService.GetStudents().ToDictionary(s => s.StudentId);

            _allItems = new List<dynamic>();
            foreach (var q in qList)
            {
                if (students.TryGetValue(q.StudentId, out var s))
                {
                    _allItems.Add(new
                    {
                        Id = q.StudentId,
                        FullName = $"{s.LastName} {s.FirstName} {s.Patronymic}",
                        s.GroupName,
                        q.Status,
                        q.SubmissionDate
                    });
                }
            }
        }

        private void ApplyFilter()
        {
            var filtered = _allItems.AsEnumerable();

            // Поиск по ФИО
            string term = (SearchBox.Text ?? "").Trim().ToLower();
            if (!string.IsNullOrEmpty(term))
            {
                filtered = filtered.Where(x =>
                    x.FullName.ToLower().Contains(term) ||
                    x.GroupName.ToLower().Contains(term)
                );
            }

            // Фильтр по статусу
            var statuses = new List<string>();
            if (ApprovedFilter.IsChecked == true) statuses.Add("Одобрена");
            if (SentFilter.IsChecked == true) statuses.Add("Отправлена");
            if (DraftFilter.IsChecked == true) statuses.Add("Черновик");

            if (statuses.Count > 0)
                filtered = filtered.Where(x => statuses.Contains(x.Status));

            QuestionnairesGrid.ItemsSource = filtered.ToList();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();
        private void Filter_Changed(object sender, RoutedEventArgs e) => ApplyFilter();
        private void ClearSearch_Click(object sender, RoutedEventArgs e) => SearchBox.Clear();

        // === УДАЛЕНИЕ ===
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (QuestionnairesGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите анкету для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Вы действительно хотите удалить выбранную анкету?\nЭто действие нельзя отменить.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                _allItems.Remove(QuestionnairesGrid.SelectedItem);
                ApplyFilter();
                MessageBox.Show("Анкета удалена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // === ДОБАВЛЕНИЕ ===
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Title = "Добавить анкету",
                Width = 350,
                Height = 280,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = Window.GetWindow(this)
            };

            var students = StubDataService.GetStudents();
            var stack = new StackPanel { Margin = new Thickness(20) };

            // Выбор студента
            var studentLabel = new TextBlock { Text = "Студент:" };
            var studentCombo = new ComboBox { Margin = new Thickness(0, 0, 0, 10) };
            foreach (var s in students)
                studentCombo.Items.Add(new
                {
                    Id = s.StudentId,
                    Name = $"{s.LastName} {s.FirstName} {s.Patronymic}"
                });
            studentCombo.DisplayMemberPath = "Name";
            studentCombo.SelectedIndex = 0;

            // Статус
            var statusLabel = new TextBlock { Text = "Статус:" };
            var statusCombo = new ComboBox { Margin = new Thickness(0, 0, 0, 10) };
            statusCombo.Items.Add("Черновик");
            statusCombo.Items.Add("Отправлена");
            statusCombo.Items.Add("Одобрена");
            statusCombo.SelectedIndex = 1;

            // Дата
            var dateLabel = new TextBlock { Text = "Дата подачи:" };
            var datePicker = new DatePicker { SelectedDate = DateTime.Today, Margin = new Thickness(0, 0, 0, 20) };

            // Кнопки
            var btnPanel = new StackPanel { Orientation = Orientation.Horizontal };
            var saveBtn = new Button { Content = "Сохранить", Width = 100, Margin = new Thickness(0, 0, 10, 0) };
            var cancelBtn = new Button { Content = "Отмена", Width = 100 };

            saveBtn.Click += (_, _) =>
            {
                if (studentCombo.SelectedItem == null || statusCombo.SelectedItem == null || datePicker.SelectedDate == null)
                {
                    MessageBox.Show("Заполните все поля.");
                    return;
                }

                var student = (dynamic)studentCombo.SelectedItem;
                var status = statusCombo.SelectedItem.ToString();
                var date = datePicker.SelectedDate.Value;

                _allItems.Add(new
                {
                    Id = student.Id,
                    FullName = student.Name,
                    GroupName = students.First(s => s.StudentId == student.Id).GroupName,
                    Status = status,
                    SubmissionDate = date
                });

                ApplyFilter();
                dialog.Close();
            };

            cancelBtn.Click += (_, _) => dialog.Close();

            btnPanel.Children.Add(saveBtn);
            btnPanel.Children.Add(cancelBtn);

            stack.Children.Add(studentLabel);
            stack.Children.Add(studentCombo);
            stack.Children.Add(statusLabel);
            stack.Children.Add(statusCombo);
            stack.Children.Add(dateLabel);
            stack.Children.Add(datePicker);
            stack.Children.Add(btnPanel);

            dialog.Content = stack;
            dialog.ShowDialog();
        }
    }
}