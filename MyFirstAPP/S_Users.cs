using System.Collections.Generic;
using MyFirstAPP.Models;

namespace MyFirstAPP
{
    public class S_Users
    {
        public static List<UserModel> Users { get; } = new List<UserModel>
        {
            new UserModel { Id = 1, Username = "Ahmed", Email = "ahmed@example.com", MobileNo = "123456789" },
            new UserModel { Id = 2, Username = "Sara", Email = "sara@example.com", MobileNo = "987654321" },
            new UserModel { Id = 3, Username = "Omar", Email = "omar@example.com", MobileNo = "567890123" },
            new UserModel { Id = 4, Username = "Lina", Email = "lina@example.com", MobileNo = "789123456" },
            new UserModel { Id = 5, Username = "Khaled",Email = "khaled@example.com", MobileNo = "321654987" }
        };
    }
}
