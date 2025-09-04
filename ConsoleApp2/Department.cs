using System;
using System.Collections.Generic;

namespace ConsoleApp2;

public partial class Department
{
    public int Id { get; set; }

    public int Building { get; set; }

    public int Financing { get; set; }

    public string Name { get; set; } = null!;

    public int FacultyId { get; set; }

    public virtual Faculty Faculty { get; set; } = null!;

    public virtual ICollection<Group> Groups { get; set; } = new List<Group>();
}
