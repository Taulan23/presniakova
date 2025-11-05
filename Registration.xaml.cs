using System;
using System.Linq;
using System.Windows;
using Presniakova.Data;
using Presniakova.Models;

namespace Presniakova
{
    public partial class Registration : Window
    {
        public Registration()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Name.Text) || string.IsNullOrWhiteSpace(Login.Text) || string.IsNullOrWhiteSpace(Password.Password))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            try
            {
                using (ShopContext context = new ShopContext())
                {
                    if (context.Users.Any(x => x.Login == Login.Text.ToLower().Trim()))
                    {
                        MessageBox.Show("Такой логин уже существует");
                        return;
                    }

                    context.Users.Add(new User
                    {
                        Name = Name.Text,
                        Lastname = Lastname.Text,
                        Number = Number.Text,
                        Login = Login.Text.ToLower().Trim(),
                        Password = Password.Password,
                        Roles = "U"
                    });

                    context.SaveChanges();
                    MessageBox.Show("Регистрация успешна!");
                    new Authorization().Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void Exit1_Click(object sender, RoutedEventArgs e)
        {
            new Authorization().Show();
            this.Close();
        }
    }
}

