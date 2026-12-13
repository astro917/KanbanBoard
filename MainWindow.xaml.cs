using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using KanbanBoard.Models;
using KanbanBoard.ViewModels;

namespace KanbanBoard
{
    public partial class MainWindow : Window
    {
        private Point _startPoint;
        private TaskItem _draggedItem;

        public MainWindow()
        {
            InitializeComponent();
            Closing += (s, e) => (DataContext as MainViewModel)?.SaveTasks();
        }

        private void List_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _startPoint = e.GetPosition(null);
        }

        private void List_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                Point mousePos = e.GetPosition(null);
                Vector diff = _startPoint - mousePos;

                if (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                    Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance)
                {
                    ListBox listBox = sender as ListBox;
                    _draggedItem = listBox?.SelectedItem as TaskItem;
                    if (_draggedItem != null)
                    {
                        DragDrop.DoDragDrop(listBox, _draggedItem, DragDropEffects.Move);
                    }
                }
            }
        }

        private void List_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent(typeof(TaskItem)) ? DragDropEffects.Move : DragDropEffects.None;
            e.Handled = true;
        }

        private void List_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(TaskItem)))
            {
                var droppedTask = e.Data.GetData(typeof(TaskItem)) as TaskItem;
                if (droppedTask == null) return;

                ListBox targetList = sender as ListBox;
                var vm = DataContext as MainViewModel;
                if (vm == null || targetList == null) return;

                string targetStatus = "";
                if (targetList == TodoList) targetStatus = "To Do";
                else if (targetList == ProgressList) targetStatus = "In Progress";
                else if (targetList == DoneList) targetStatus = "Done";

                if (!string.IsNullOrEmpty(targetStatus))
                {
                    vm.MoveTaskToStatus(droppedTask, targetStatus);
                }
            }
        }
    }
}