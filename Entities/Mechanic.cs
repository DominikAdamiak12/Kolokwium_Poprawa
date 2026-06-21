using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium_Poprawa.Entities;

[Table("Mechanic")]
public class Mechanic
{
    [Key]
    [Column("mechanic_id")]
    public int MechanicId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("first_name")]
    public string FirstName { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    [Column("last_name")]
    public string LastName { get; set; } = null!;

    [Required]
    [MaxLength(14)]
    [Column("licence_number")]
    public string LicenceNumber { get; set; } = null!;

    public ICollection<Visit> Visits { get; set; } = new List<Visit>();
}
