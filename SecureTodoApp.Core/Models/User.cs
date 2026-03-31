using System;
using System.Collections.Generic;

namespace SecureTodoApp.Core.Models
{
    public class User  // Должен быть public!
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<TodoItem> Todos { get; set; } = new();
    }
}