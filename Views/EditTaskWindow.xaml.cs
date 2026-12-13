using System.Windows;
using KanbanBoard.Models;

namespace KanbanBoard.Views
{
    public partial class EditTaskWindow : Window
    {
        private readonly TaskItem _task;

        public EditTaskWindow(TaskItem task)
        {
            InitializeComponent();
            _task = task;
            TitleBox.Text = task.Title;
            PriorityBox.Text = task.Priority;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                MessageBox.Show("Название не может быть пустым!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            _task.Title = TitleBox.Text;
            _task.Priority = PriorityBox.Text;
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}