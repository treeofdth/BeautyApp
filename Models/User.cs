using System;
using System.Collections.Generic;

namespace BeautyApp.Models;

public partial class User
{
    public int Id { get; set; }

    public string? Login { get; set; }

    public string? Password { get; set; }

    public string? FirstName { get; set; }

    public string? SecondName { get; set; }

    public string? Role { get; set; }

    public virtual ICollection<Note> Notes { get; set; } = new List<Note>();
}
