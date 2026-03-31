using SecureTodoApp.Core.Models;
using SecureTodoApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SecureTodoApp.WPF
{
    /// <summary>
    /// Логика взаимодействия для CreateTodoWindow.xaml
    /// </summary>
    public partial class CreateTodoWindow : Window
    {
        private readonly int _userId;
        private readonly TodoService _todoService;
        private readonly TodoItem _taskToEdit;
        private readonly bool _isEditMode;
        public CreateTodoWindow(int userId, TodoService todoService)
        {
            InitializeComponent();
            _userId = userId;
            _todoService = todoService;
            _isEditMode = false;

            WindowTitle.Text = "Создать новую задачу";
            DueDatePicker.SelectedDate = DateTime.Today.AddDays(7); 

            Loaded += (s, e) => TitleBox.Focus();
        }

       
        public CreateTodoWindow(int userId, TodoService todoService, TodoItem task)
            : this(userId, todoService)
        {
            _taskToEdit = task;
            _isEditMode = true;

            WindowTitle.Text = "Изменить задачу";

            
            TitleBox.Text = task.Title;
            DescriptionBox.Text = task.Description;
            TagBox.Text = task.Tag ?? "";

            if (task.DueDate.HasValue)
            {
                DueDatePicker.SelectedDate = task.DueDate.Value;
            }
            else
            {
                DueDatePicker.SelectedDate = DateTime.Today.AddDays(7);
            }

            // Показываем чекбокс статуса
            CompletedCheckBox.Visibility = Visibility.Visible;
            CompletedCheckBox.IsChecked = task.IsCompleted;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                MessageBox.Show("Введите заголовок задачи", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                TitleBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(DescriptionBox.Text))
            {
                MessageBox.Show("Введите описание задачи", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                DescriptionBox.Focus();
                return;
            }

            try
            {
                string title = TitleBox.Text.Trim();
                string description = DescriptionBox.Text.Trim();
                string tag = string.IsNullOrWhiteSpace(TagBox.Text) ? null : TagBox.Text.Trim();
                DateTime? dueDate = DueDatePicker.SelectedDate;
                bool isCompleted = CompletedCheckBox.IsChecked ?? false;

                if (_isEditMode && _taskToEdit != null)
                {
                   
                    bool success = _todoService.UpdateTodo(
                        _taskToEdit.Id,
                        _userId,
                        title,
                        description,
                        tag,
                        dueDate,
                        isCompleted
                    );

                    if (success)
                    {
                        MessageBox.Show("Задача успешно обновлена", "Успех");
                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при обновлении задачи", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    
                    var todo = _todoService.CreateTodo(_userId, title, description, tag, dueDate);
                    MessageBox.Show("Задача успешно создана", "Успех");
                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}