using FinalExam10.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Team:BaseEntity
{

    [Required]
    [StringLength(50)]
    public string FullName { get; set; }

    [Required]
    [StringLength(50)]
    public string Role { get; set; }

    [Required]
    [StringLength(250)]
    public string Description { get; set; }

    public string ImageUrl { get; set; }

    [NotMapped]
    public IFormFile ImageFile { get; set; }
}