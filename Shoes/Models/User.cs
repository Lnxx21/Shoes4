using System;
using System.Collections.Generic;


namespace Shoes.Models;

public class User
{
    public int IdUsers { get; set; }

    public string EmployeeRole { get; set; } = "";

    public string Surname { get; set; } = "";

    public string Name { get; set; } = "";

    public string Patronymic { get; set; } = "";

    public string Login { get; set; } = "";

    public string Password { get; set; } = "";

    public string FullName
    {
        get
        {
            return $"{Surname} {Name} {Patronymic}".Trim();
        }
    }
}