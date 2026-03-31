using SecureTodoApp.Core.Models;
using System;
using System.Collections.Generic;

namespace SecureTodoApp.Services.Interfaces
{
        public interface ITodoService
        {
            TodoItem CreateTodo(int userId, string title, string description, string? tag, DateTime? dueDate);
        List<TodoItem> GetUserTodos(int userId);
            TodoItem? GetTodo(int todoId, int userId);
            List<TodoItem> SearchTodos(int userId, string searchTerm);
            List<TodoItem> FilterByTag(int userId, string tag);
            List<TodoItem> SortByDueDate(int userId, bool ascending);
            bool ToggleComplete(int todoId, int userId);
        bool UpdateTodo(int todoId, int userId, string title, string description,
               string? tag, DateTime? dueDate, bool isCompleted);
        bool DeleteTodo(int todoId, int userId);
            (int added, int skipped) ImportFromCsv(int userId, string filePath);
            bool ExportToFile(int userId, string filePath);
        }
    }

