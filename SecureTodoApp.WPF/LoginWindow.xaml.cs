using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using SecureTodoApp.Services.Interfaces;
using SecureTodoApp.Data;
using SecureTodoApp.Core.Models;
using SecureTodoApp.Services;


namespace SecureTodoApp.WPF
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly AppDbContext _context;
        private readonly AuthService _authService;

        public LoginWindow()
        {
            InitializeComponent();

            _context = new AppDbContext();
            _authService = new AuthService(_context);
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageText.Text = "Заполните все поля";
                return;
            }

            var result = _authService.Login(username, password);

            if (result.success && result.user != null)
            {
                
                this.Hide();

               
                var mainWindow = new MainWindow(result.user);
                mainWindow.Closed += (s, args) => this.Close();
                mainWindow.Show();
            }
            else
            {
                MessageText.Text = result.message;
            }
        }

        private void RegisterBtn_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageText.Text = "Заполните все поля";
                return;
            }

            var result = _authService.Register(username, password);
            MessageText.Text = result.message;
        }
    }
}