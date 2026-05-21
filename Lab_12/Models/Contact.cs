using System.ComponentModel.DataAnnotations;

namespace Lab_12.Models;

public partial class Contact
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(20)]
    public string Phone { get; set; } = null!;
}