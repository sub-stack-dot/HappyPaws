using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HappyPaws
{
    public class User
    {
        public int Id { get; set; } // Primary key
        public string Username { get; set; } // Username column
        public string Password { get; set; } // Password column
    }
}