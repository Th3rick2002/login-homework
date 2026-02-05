using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

[Table( "rooms")]
public class Room
{
    [Key]
    [Column("id_room")]
    public int IdRoom {get; set;}
    
    [Required]
    [Column("room_number")]
    public int RoomNumber {get; set;}

    [Required]
    [MaxLength(255)]
    [Column("description")]
    public String Description { get; set; }
    
    [Required]
    [Column("number_guests")]
    public int NumberGuests {get; set;}
}