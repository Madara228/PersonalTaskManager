using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

namespace PersonalTaskManager
{
    public partial class MainWindow : Window
    {
        private List<Task> tasks = new List<Task>();
        private DispatcherTimer reminderTimer;

        public MainWindow()
        {
            InitializeComponent();
            SetupReminderTimer();
            LoadTasks();
        }

        private void SetupReminderTimer()
        {
            reminderTimer = new DispatcherTimer();
            reminderTimer.Interval = TimeSpan.FromMinutes(1);
            reminderTimer.Tick += CheckForReminders;
            reminderTimer.Start();
        }

        private void LoadTasks()
        {
            tasks = DataManager.LoadTasks();
            listViewTasks.ItemsSource = tasks;
        }

        private void SaveTasks()
        {
            DataManager.SaveTasks(tasks);
        }

        private void CheckForReminders(object sender, EventArgs e)
        {
            foreach (var task in tasks.Where(t => t.ShouldNotify()))
            {
                MessageBox.Show($"Завтра истекает срок выполнения: {task.Title}",
                    "Напоминание о задаче",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void ListView_PreviewMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var listView = sender as System.Windows.Controls.ListView;
            if (listView != null)
            {
                var element = e.OriginalSource as System.Windows.FrameworkElement;
                if (element != null && element.DataContext == null)
                {
                    listView.SelectedItem = null;
                    e.Handled = true;
                    return;
                }

                if (listView.SelectedItem != null && element != null && element.DataContext == listView.SelectedItem)
                {
                    listView.SelectedItem = null;
                    e.Handled = true;
                }
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new TaskDialog();
            if (dialog.ShowDialog() == true)
            {
                tasks.Add(dialog.Task);
                SaveTasks();
                listViewTasks.Items.Refresh();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (listViewTasks.SelectedItem is Task selectedTask)
            {
                var dialog = new TaskDialog(selectedTask);
                if (dialog.ShowDialog() == true)
                {
                    SaveTasks();
                    listViewTasks.Items.Refresh();
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу для редактирования");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (listViewTasks.SelectedItem is Task selectedTask)
            {
                if (MessageBox.Show("Удалить задачу?", "Подтверждение",
                    MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    tasks.Remove(selectedTask);
                    SaveTasks();
                    listViewTasks.Items.Refresh();
                }
            }
        }

        private void BtnInProgress_Click(object sender, RoutedEventArgs e)
        {
            if (listViewTasks.SelectedItem is Task selectedTask)
            {
                selectedTask.Status = "В процессе";
                SaveTasks();
                listViewTasks.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Выберите задачу для изменения статуса");
            }
        }

        private void BtnComplete_Click(object sender, RoutedEventArgs e)
        {
            if (listViewTasks.SelectedItem is Task selectedTask)
            {
                selectedTask.Status = "Выполнено";
                SaveTasks();
                listViewTasks.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Выберите задачу для изменения статуса");
            }
        }

        private void BtnToTray_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция свернуть в трей будет добавлена позже");
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            SaveTasks();
        }
    }
}