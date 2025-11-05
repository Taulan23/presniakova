using System;
using System.Linq;
using Presniakova.Data;
using Presniakova.Models;

namespace Presniakova
{
    internal class AddData
    {
        public static void roleInfo()
        {
            using (ShopContext context = new ShopContext())
            {
                context.Roles.AddRange(new Role[] 
                { 
                    new Role() { Roles = "User" },
                    new Role() { Roles = "Admin" }
                });
                context.SaveChanges();
            }
        }

        public static void userInfo()
        {
            using (ShopContext context = new ShopContext())
            {
                context.Users.AddRange(new User[]
                {
                    new User() { Name = "User", Number = "8 987 345 890", Lastname = "user", Login = "1", Password = "1", Roles = "U" },
                    new User() { Name = "Admin", Number = "8 909 567 543", Lastname = "admin", Login = "2", Password = "2", Roles = "A" }
                });
                context.SaveChanges();
            }
        }
    }
}

