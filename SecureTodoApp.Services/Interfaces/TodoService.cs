using Microsoft.EntityFrameworkCore;
using SecureTodoApp.Core.Models;
using SecureTodoApp.Data;
using SecureTodoApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace SecureTodoApp.Services
{
    public class TodoService : ITodoService
    {
        private readonly AppDbContext _context;

        public TodoService(AppDbContext context)
        {
            _context = context;
        }

        public TodoItem CreateTodo(int userId, string title, string description, string? tag, DateTime? dueDate)
        {
            var todo = new TodoItem
            {
                UserId = userId,
                Title = title,
                Description = description, 
                Tag = tag,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow,
                DueDate = dueDate
            };

            _context.TodoItems.Add(todo);
            _context.SaveChanges();

            return todo;
        }
       
        public List<TodoItem> GetUserTodos(int userId)
        {
            return _context.TodoItems
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToList();
        }

        public TodoItem? GetTodo(int todoId, int userId)
        {
            return _context.TodoItems
                .FirstOrDefault(t => t.Id == todoId && t.UserId == userId);
        }

        public List<TodoItem> SearchTodos(int userId, string searchTerm)
        {
            return _context.TodoItems
                .Where(t => t.UserId == userId &&
                           (t.Title.Contains(searchTerm) ||
                            t.Description.Contains(searchTerm) ||
                            (t.Tag != null && t.Tag.Contains(searchTerm))))
                .ToList();
        }

        public List<TodoItem> FilterByTag(int userId, string tag)
        {
            return _context.TodoItems
                .Where(t => t.UserId == userId && t.Tag == tag)
                .ToList();
        }

        public List<TodoItem> SortByDueDate(int userId, bool ascending = true)
        {
            var query = _context.TodoItems.Where(t => t.UserId == userId);

            return ascending
                ? query.OrderBy(t => t.DueDate ?? DateTime.MaxValue).ToList()
                : query.OrderByDescending(t => t.DueDate ?? DateTime.MinValue).ToList();
        }

        public bool ToggleComplete(int todoId, int userId)
        {
            var todo = _context.TodoItems
                .FirstOrDefault(t => t.Id == todoId && t.UserId == userId);

            if (todo == null) return false;

            todo.IsCompleted = !todo.IsCompleted;
            _context.SaveChanges();

            return true;
        }
        public bool UpdateTodo(int todoId, int userId, string title, string description,
                     string? tag, DateTime? dueDate, bool isCompleted)
        {
            try
            {
                var todo = _context.TodoItems
                    .FirstOrDefault(t => t.Id == todoId && t.UserId == userId);

                if (todo == null) return false;

                todo.Title = title;
                todo.Description = description;
                todo.Tag = tag;
                todo.DueDate = dueDate;
                todo.IsCompleted = isCompleted;

                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }


        public bool DeleteTodo(int todoId, int userId)
        {
            var todo = _context.TodoItems
                .FirstOrDefault(t => t.Id == todoId && t.UserId == userId);

            if (todo == null) return false;

            _context.TodoItems.Remove(todo);
            _context.SaveChanges();

            return true;
        }

        public (int added, int skipped) ImportFromCsv(int userId, string filePath)
        {
            int added = 0;
            int skipped = 0;

            try
            {
                var lines = File.ReadAllLines(filePath);

                
                var dataLines = lines.FirstOrDefault()?.Contains("Заголовок") == true
                    ? lines.Skip(1)
                    : lines;

                foreach (var line in dataLines)
                {
                    var parts = line.Split(',');
                    if (parts.Length >= 2)
                    {
                        string title = parts[0].Trim();
                        string description = parts[1].Trim();
                        string? tag = parts.Length > 2 ? parts[2].Trim() : null;

                        
                        if (string.IsNullOrWhiteSpace(tag)) tag = null;

                        DateTime? dueDate = null;
                        if (parts.Length > 6 && DateTime.TryParse(parts[6].Trim(), out DateTime parsedDate))
                        {
                            dueDate = parsedDate;
                        }

                        CreateTodo(userId, title, description, tag, dueDate);
                        added++;
                    }
                    else
                    {
                        skipped++;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка импорта: {ex.Message}");
            }

            return (added, skipped);
        }

        public bool ExportToFile(int userId, string filePath)
        {
            try
            {
                var todos = GetUserTodos(userId);

                
                bool isCsv = Path.GetExtension(filePath).Equals(".csv", StringComparison.OrdinalIgnoreCase);

                var lines = new List<string>
        {
            isCsv
                ? "Заголовок,Описание,Тег,Выполнено,Дата создания,Срок выполнения,ID"
                : "ID\tЗаголовок\tОписание\tТег\tВыполнено\tДата создания\tСрок выполнения"
        };

                foreach (var todo in todos)
                {
                    string separator = isCsv ? "," : "\t";

                    lines.Add(
                        $"{todo.Title}{separator}" +
                        $"{todo.Description.Replace(",", ";").Replace("\t", " ")}{separator}" +
                        $"{todo.Tag ?? ""}{separator}" +
                        $"{todo.IsCompleted}{separator}" +
                        $"{todo.CreatedAt:yyyy-MM-dd}{separator}" +
                        $"{todo.DueDate:yyyy-MM-dd}{separator}" +
                        $"{todo.Id}"
                    );
                }

                File.WriteAllLines(filePath, lines, Encoding.UTF8);
                return true;
            }
            catch (Exception ex)
            {
                // Логирование ошибки
                System.Diagnostics.Debug.WriteLine($"Export error: {ex.Message}");
                return false;
            }
        }
    }
}