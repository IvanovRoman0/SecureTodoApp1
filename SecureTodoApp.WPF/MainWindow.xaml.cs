using Microsoft.Win32;
using SecureTodoApp.Core.Models;
using SecureTodoApp.Data;
using SecureTodoApp.Services;
using SecureTodoApp.Services.Interfaces;
using System;
using System.Windows;
using System.Windows.Controls;

namespace SecureTodoApp.WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private User _currentUser;
        private AppDbContext _context;
        private TodoService _todoService;
        private TodoItem _selectedTask;
        private List<TodoItem> _allTasks;

        public MainWindow(User user)
        {
            InitializeComponent();

            _currentUser = user;
            _context = new AppDbContext();
            _todoService = new TodoService(_context);

            UserInfo.Text = $"Пользователь: {user.Username}";
            LoadAllTasks();
        }

        private void LoadAllTasks()
        {
            try
            {
                _allTasks = _todoService.GetUserTodos(_currentUser.Id);
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void ApplyFilters()
        {
            if (_allTasks == null) return;

            var filtered = _allTasks.AsEnumerable();

            // Фильтр поиска
            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
            {
                string search = SearchBox.Text.ToLower();
                filtered = filtered.Where(t =>
                    t.Title.ToLower().Contains(search) ||
                    t.Description.ToLower().Contains(search));
            }

            // Фильтр по тегу
            if (!string.IsNullOrWhiteSpace(TagFilterBox.Text))
            {
                string tag = TagFilterBox.Text.Trim();
                filtered = filtered.Where(t =>
                    t.Tag != null && t.Tag.ToLower().Contains(tag.ToLower()));
            }

            TasksList.ItemsSource = filtered.ToList();
        }

        private void TasksList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedTask = TasksList.SelectedItem as TodoItem;

            bool hasSelection = _selectedTask != null;
            EditBtn.IsEnabled = hasSelection;
            CompleteBtn.IsEnabled = hasSelection;
            DeleteBtn.IsEnabled = hasSelection;
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            LoadAllTasks();
        }

        private void CreateBtn_Click(object sender, RoutedEventArgs e)
        {
            var createWindow = new CreateTodoWindow(_currentUser.Id, _todoService)
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (createWindow.ShowDialog() == true)
            {
                LoadAllTasks();
            }
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTask != null)
            {
                var editWindow = new CreateTodoWindow(_currentUser.Id, _todoService, _selectedTask)
                {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                if (editWindow.ShowDialog() == true)
                {
                    LoadAllTasks();
                }
            }
        }

        private void CompleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTask != null)
            {
                try
                {
                    _todoService.ToggleComplete(_selectedTask.Id, _currentUser.Id);
                    MessageBox.Show("Статус изменен");
                    LoadAllTasks();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTask != null)
            {
                var result = MessageBox.Show($"Удалить задачу '{_selectedTask.Title}'?",
                                           "Подтверждение", MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _todoService.DeleteTodo(_selectedTask.Id, _currentUser.Id);
                        MessageBox.Show("Задача удалена");
                        LoadAllTasks();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}");
                    }
                }
            }
        }

        private void ImportBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                Title = "Импорт задач"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var (added, skipped) = _todoService.ImportFromCsv(_currentUser.Id, dialog.FileName);
                    MessageBox.Show($"Импорт завершен!\nДобавлено задач: {added}\nПропущено строк: {skipped}",
                                  "Импорт", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadAllTasks();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка импорта: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ExportBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt",
                FileName = $"tasks_{_currentUser.Username}_{DateTime.Now:yyyyMMdd_HHmmss}",
                Title = "Экспорт задач",
                DefaultExt = ".csv"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    bool success = _todoService.ExportToFile(_currentUser.Id, dialog.FileName);

                    if (success)
                    {
                        MessageBox.Show($"Задачи успешно экспортированы в файл:\n{dialog.FileName}",
                                      "Экспорт завершен", MessageBoxButton.OK, MessageBoxImage.Information);

                      
                        if (MessageBox.Show("Открыть папку с файлом?", "Вопрос",
                            MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                        {
                            System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{dialog.FileName}\"");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при экспорте файла", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        // ФИЛЬТРАЦИЯ
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void TagFilterBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }
    }
}