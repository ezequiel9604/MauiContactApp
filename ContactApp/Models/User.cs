using System;
using System.Collections.Generic;
using System.Text;

namespace ContactApp.Models
{
    public class User
    {
        public string _Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;   
        public string Password { get; set; } = string.Empty;

        public User() { }

        public User(string name, string email, string password)
        {
            Name = name;
            Email = email;
            Password = password;
        }
    }
}
