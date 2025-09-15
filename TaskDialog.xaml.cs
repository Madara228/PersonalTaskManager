using System;
using System.Windows;

namespace PersonalTaskManager
{
    public partial class TaskDialog : Window
    {
        public Task Task { get; private set; }

        public TaskDialog()
        {
            InitializeComponent();
            Task = new Task();
            dpDeadline.SelectedDate = DateTime.Today.AddDays(1);
            cbPriority.SelectedIndex = 1;
            cbComplexity.SelectedIndex = 1;
            cbStatus.SelectedIndex = 0;
        }

        public TaskDialog(Task existingTask) : this()
        {
            Task = existingTask;
            txtTitle.Text = existingTask.Title;
            txtDescription.Text = existingTask.Description;
            dpDeadline.SelectedDate = existingTask.Deadline;
            cbPriority.Text = existingTask.Priority;
            cbComplexity.Text = existingTask.Complexity;
            cbStatus.Text = existingTask.Status;
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название задачи!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dpDeadline.SelectedDate == null)
            {
                MessageBox.Show("Выберите срок выполнения!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Task.Title = txtTitle.Text.Trim();
            Task.Description = txtDescription.Text.Trim();
            Task.Deadline = dpDeadline.SelectedDate.Value;
            Task.Priority = cbPriority.Text;
            Task.Complexity = cbComplexity.Text;
            Task.Status = cbStatus.Text;

            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}