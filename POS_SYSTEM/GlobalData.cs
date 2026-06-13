using System;
using System.Collections.Generic;
using System.Text;

namespace POS_SYSTEM
{
    public static class GlobalData
    {
        public static int CurrentUserID { get; set; }
        public static string CurrentUserName { get; set; } = "";
        public static string CurrentUserRole { get; set; } = "";
    }
}
