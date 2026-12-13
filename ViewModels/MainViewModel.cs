using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using KanbanBoard.Models;
using KanbanBoard.Services;

namespace KanbanBoard.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TaskItem> ToDoTasks { get; set; } = new ObservableCollection<TaskItem>();
        public ObservableCollection<TaskItem> InProgressTasks { get; set; } = new ObservableCollection<TaskItem>();
        public ObservableCollection<TaskItem> DoneTasks { get; set; } = new ObservableCollection<TaskItem>();

        private string _newTaskTitle;
        public string NewTaskTitle
        {
            get => _newTaskTitle;
            set { _newTaskTitle = value; OnPropertyChanged(); }
        }

        private TaskItem _selectedTask;
        public TaskItem SelectedTask
        {
            get => _selectedTask;
            set { _selectedTask = value; OnPropertyChanged(); }
        }

        public ICommand AddTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }
        public ICommand EditTaskCommand { get; }

        public MainViewModel()
        {
            LoadTasks();
            AddTaskCommand = new RelayCommand(AddTask);
            DeleteTaskCommand = new RelayCommand(DeleteTask, CanModifyTask);
            EditTaskCommand = new RelayCommand(EditTask, CanModifyTask);
        }

        private void LoadTasks()
        {
            var tasks = FileService.LoadData();
            if (tasks.Count == 0)
            {
                ToDoTasks.Add(new TaskItem { Title = "Пример задачи", Description = "Описание", Status = "To Do", Priority = "High" });
            }
            else
            {
                foreach (var t in tasks)
                {
                    if (t.Status == "To Do") ToDoTasks.Add(t);
                    else if (t.Status == "In Progress") InProgressTasks.Add(t);
                    else if (t.Status == "Done") DoneTasks.Add(t);
                }
            }
        }

        public void SaveTasks()
        {
            var allTasks = ToDoTasks.Concat(InProgressTasks).Concat(DoneTasks).ToList();
            FileService.SaveData(allTasks);
        }

        private void AddTask(object obj)
        {
            if (!string.IsNullOrWhiteSpace(NewTaskTitle))
            {
                ToDoTasks.Add(new TaskItem { Title = NewTaskTitle, Description = "", Status = "To Do", Priority = "Medium" });
                NewTaskTitle = string.Empty;
                SaveTasks();
            }
        }

        private void DeleteTask(object obj)
        {
            if (SelectedTask == null) return;
            if (ToDoTasks.Contains(SelectedTask)) ToDoTasks.Remove(SelectedTask);
            else if (InProgressTasks.Contains(SelectedTask)) InProgressTasks.Remove(SelectedTask);
            else if (DoneTasks.Contains(SelectedTask)) DoneTasks.Remove(SelectedTask);
            SaveTasks();
        }

        public void MoveTaskToStatus(TaskItem task, string targetStatus)
        {
            if (task == null || task.Status == targetStatus) return;

            ToDoTasks.Remove(task);
            InProgressTasks.Remove(task);
            DoneTasks.Remove(task);

            task.Status = targetStatus;

            if (targetStatus == "To Do") ToDoTasks.Add(task);
            else if (targetStatus == "In Progress") InProgressTasks.Add(task);
            else if (targetStatus == "Done") DoneTasks.Add(task);

            SaveTasks();
        }

        private void EditTask(object obj)
        {
            if (SelectedTask == null) return;
            var editWindow = new Views.EditTaskWindow(SelectedTask);
            if (editWindow.ShowDialog() == true) SaveTasks();
        }

        private bool CanModifyTask(object obj) => SelectedTask != null;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}