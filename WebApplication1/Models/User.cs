using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table("users")]
public class User
{
    [Column("id")]
    public Guid Id {get; set;}
    
    [Required]
    [MaxLength(20)]
    [Column("username")]
    public String Username {get; set;}
    
    [Required]
    [MaxLength(255)]
    [Column("password")]
    public String Password {get; set;}
    
    
}