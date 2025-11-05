using System;
using System.Linq;
using System.Windows;
using Presniakova.Data;
using Presniakova.Models;

namespace Presniakova
{
    public partial class Table : Window
    {
        public Table()
        {
            InitializeComponent();
            LoadTasks();
        }

        private void LoadTasks()
        {
            try
            {
                using (ShopContext context = new ShopContext())
                {
                    TasksDataGrid.ItemsSource = context.TaskItems.Where(t => t.UserId == Authorization.idUser).ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new TaskInputDialog();
            if (dialog.ShowDialog() != true) return;

            try
            {
                using (ShopContext context = new ShopContext())
                {
                    context.TaskItems.Add(new TaskItem
                    {
                        Title = dialog.TaskTitle ?? string.Empty,
                        Description = dialog.TaskDescription ?? string.Empty,
                        UserId = Authorization.idUser,
                        IsCompleted = false
                    });
                    context.SaveChanges();
                    LoadTasks();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (TasksDataGrid.SelectedItem is not TaskItem selectedTask)
            {
                MessageBox.Show("Выберите задачу");
                return;
            }

            if (MessageBox.Show("Удалить задачу?", "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            try
            {
                using (ShopContext context = new ShopContext())
                {
                    var task = context.TaskItems.Find(selectedTask.Id);
                    if (task != null)
                    {
                        context.TaskItems.Remove(task);
                        context.SaveChanges();
                        LoadTasks();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void ToggleComplete_Click(object sender, RoutedEventArgs e)
        {
            if (TasksDataGrid.SelectedItem is not TaskItem selectedTask)
            {
                MessageBox.Show("Выберите задачу");
                return;
            }

            try
            {
                using (ShopContext context = new ShopContext())
                {
                    var task = context.TaskItems.Find(selectedTask.Id);
                    if (task != null)
                    {
                        task.IsCompleted = !task.IsCompleted;
                        context.SaveChanges();
                        LoadTasks();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void TasksDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadTasks();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            new Profile().Show();
            this.Close();
        }
    }
}

