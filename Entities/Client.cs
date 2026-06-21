using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium_Poprawa.Entities;

[Table("Client")]
public class Client
{
    [Key]
    [Column("client_id")]
    public int ClientId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("first_name")]
    public string FirstName { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    [Column("last_name")]
    public string LastName { get; set; } = null!;

    [Column("date_of_birth")]
    public DateTime DateOfBirth { get; set; }

    public ICollection<Visit> Visits { get; set; } = new List<Visit>();
}
