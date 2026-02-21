using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission06_Clarke.Models;

[Table("Movies")] // Requirement: Map to the correct table name in your .sqlite file
public class Movie
{
    [Key]
    [Required]
    public int MovieId { get; set; }

    [ForeignKey("CategoryId")]
    public int? CategoryId { get; set; }
    public Category? Category { get; set; } // Navigation property for CategoryName

    [Required(ErrorMessage = "Title is required.")]
    public string Title { get; set; }

    [Required(ErrorMessage = "Year is required.")]
    [Range(1888, int.MaxValue, ErrorMessage = "Year must be 1888 or later.")] // Requirement: Year >= 1888
    public int Year { get; set; }

    // Use 'string?' to allow existing NULLs in the DB to load without crashing
    public string? Director { get; set; }
    public string? Rating { get; set; }

    [Required] // Requirement: Edited is required
    public bool Edited { get; set; }

    public string? LentTo { get; set; }

    [Required] // Requirement: CopiedToPlex is required
    public bool CopiedToPlex { get; set; }

    [StringLength(25, ErrorMessage = "Notes cannot be longer than 25 characters.")]
    public string? Notes { get; set; }
}