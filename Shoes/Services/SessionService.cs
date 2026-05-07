using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Shoes.Models;

namespace Shoes.Services;

public static class SessionService
{
    public static User? CurrentUser { get; set; }

    public static bool IsGuest { get; set; }

    public static string UserFullName
    {
        get
        {
            if (IsGuest || CurrentUser == null)
            {
                return "Гость";
            }

            return CurrentUser.FullName;
        }
    }
}