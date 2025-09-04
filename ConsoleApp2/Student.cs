using System;
using System.Collections.Generic;

namespace ConsoleApp2;

public partial class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Rating { get; set; }

    public string Surname { get; set; } = null!;

    public virtual ICollection<GroupsStudent> GroupsStudents { get; set; } = new List<GroupsStudent>();
}
