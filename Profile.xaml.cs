using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using Presniakova.Data;
using Presniakova.Models;
using Microsoft.Win32;

namespace Presniakova
{
    public partial class Profile : Window
    {
        public Profile()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            try
            {
                using (ShopContext context = new ShopContext())
                {
                    var user = context.Users.FirstOrDefault(a => a.Id == Authorization.idUser);
                    if (user == null) return;

                    Password.Text = user.Password;
                    Lastname.Text = user.Lastname;
                    Name.Text = user.Name;
                    Number.Text = user.Number;

                    if (user.Photo != null)
                    {
                        Image.Source = BitmapFrame.Create(new MemoryStream(user.Photo));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private byte[]? ConverteImageToByte(string image)
        {
            if (!File.Exists(image)) return null;
            return File.ReadAllBytes(image);
        }

        private void ChangePhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Изображения|*.jpg;*.jpeg;*.png";

            if (dialog.ShowDialog() != true) return;

            var imageByte = ConverteImageToByte(dialog.FileName);
            if (imageByte == null) return;

            try
            {
                using (ShopContext context = new ShopContext())
                {
                    var user = context.Users.FirstOrDefault(a => a.Id == Authorization.idUser);
                    if (user == null) return;

                    Image.Source = BitmapFrame.Create(new MemoryStream(imageByte));
                    user.Photo = imageByte;
                    context.SaveChanges();
                    MessageBox.Show("Фото обновлено!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (ShopContext context = new ShopContext())
                {
                    var user = context.Users.FirstOrDefault(a => a.Id == Authorization.idUser);
                    if (user == null) return;

                    user.Name = Name.Text;
                    user.Lastname = Lastname.Text;
                    user.Number = Number.Text;
                    user.Password = Password.Text;
                    context.SaveChanges();
                    MessageBox.Show("Данные сохранены!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            new Table().Show();
            this.Close();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            new Authorization().Show();
            this.Close();
        }
    }
}

