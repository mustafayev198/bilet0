using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

    public class Team:BaseEntity
    {
    [MaxLength(50)]
     public string FullName { get; set; }
    [Required]
     public string Position { get; set; }
     public string Description { get; set; }
     public string ImageUrl { get; set; }

    }
