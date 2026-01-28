using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class User
{
    public int Id {get; set;}
    
    [Required]
    [MaxLength(20)]
    public String Username {get; set;}
    
    [Required]
    [MaxLength(255)]
    public String Password {get; set;}
    
    
}