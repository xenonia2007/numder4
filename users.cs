using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Numberfour_kapcha
{
    public class AppUser
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // "admin" или "user"
        public bool IsBlocked { get; set; } // Заблокирован ли
    }
}
