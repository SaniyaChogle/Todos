using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;


namespace Todos.Models;

public class Todo{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Notes { get; set; } = string.Empty;

    [Required]
    public DateTime DueDate { get; set; }


    [Required]
    public string AssignedTo { get; set; } = string.Empty;

    [Required]
    [DefaultValue(false)]
    public bool IsCompleted { get; set; }
}

