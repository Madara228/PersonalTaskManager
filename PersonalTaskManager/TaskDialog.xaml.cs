using System;
using System.Windows;

namespace PersonalTaskManager
{
    public partial class TaskDialog : Window
    {
        public Task Task { get; private set; }

        // Конструктор для новой задачи
        public TaskDialog()
        {
            InitializeComponent();
            Task = new Task();
            dpDeadline.SelectedDate = DateTime.Today.AddDays(1);
            cbPriority.SelectedIndex = 1;
            cbComplexity.SelectedIndex = 1;
        }

        // Конструктор для редактирования существующей задачи
        public TaskDialog(Task existingTask) : this()
        {
            Task = existingTask;
            txtTitle.Text = existingTask.Title;
            txtDescription.Text = existingTask.Description;
            dpDeadline.SelectedDate = existingTask.Deadline;
            cbPriority.Text = existingTask.Priority;
            cbComplexity.Text = existingTask.Complexity;
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название задачи!");
                return;
            }

            Task.Title = txtTitle.Text;
            Task.Description = txtDescription.Text;
            Task.Deadline = dpDeadline.SelectedDate ?? DateTime.Today.AddDays(1);
            Task.Priority = cbPriority.Text;
            Task.Complexity = cbComplexity.Text;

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