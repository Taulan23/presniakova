using System;
using System.Linq;
using System.Windows;
using Presniakova.Data;
using Presniakova.Models;

namespace Presniakova
{
    public partial class Authorization : Window
    {
        public static int idUser;

        public Authorization()
        {
            InitializeComponent();
        }

        private void Authorization1_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Login.Text))
            {
                MessageBox.Show("Введите логин");
                return;
            }
            if (string.IsNullOrWhiteSpace(Password.Password))
            {
                MessageBox.Show("Введите пароль");
                return;
            }

            try
            {
                using (ShopContext context = new ShopContext())
                {
                    var user = context.Users.FirstOrDefault(x => x.Login == Login.Text.ToLower().Trim() && x.Password == Password.Password);

                    if (user == null)
                    {
                        MessageBox.Show("Такого пользователя нет");
                        return;
                    }

                    idUser = user.Id;

                    if (user.Roles == "A" || user.Roles == "Admin")
                    {
                        new Profile().Show();
                        this.Close();
                    }
                    else
                    {
                        new UserProfile().Show();
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();
            this.Close();
        }
    }
}

