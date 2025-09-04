using System;
using System.Collections.Generic;

namespace ConsoleApp2;

public partial class GroupsStudent
{
    public int Id { get; set; }

    public int GroupId { get; set; }

    public int StudentId { get; set; }

    public virtual Group Group { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
