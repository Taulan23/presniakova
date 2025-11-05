using System;
using System.Linq;
using System.Windows;
using Presniakova.Data;

namespace Presniakova
{
    public class Program
    {
        [STAThread]
        public static void Main()
        {
            try
            {
                InitializeDatabase();
                App app = new App();
                app.InitializeComponent();
                app.Run();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Критическая ошибка при запуске приложения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static void InitializeDatabase()
        {
            using (ShopContext context = new ShopContext())
            {
                context.Database.EnsureCreated();
                if (!context.Roles.Any()) AddData.roleInfo();
                if (!context.Users.Any()) AddData.userInfo();
            }
        }
    }
}

