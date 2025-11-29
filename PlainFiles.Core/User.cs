using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlainFiles.Core
{
    public class User
    {
        public string UserName { get; set; } = "";
        public string Password { get; set; } = "";
        public bool IsBlocked { get; set; }
    }
}
