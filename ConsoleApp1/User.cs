using System;
using System.Collections.Generic;

namespace ConsoleApp1;

public partial class User
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;///NOT NULL  

    public string? Email { get; set; }///ALLOW NULL
}
