using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium_Poprawa.Entities;

[Table("Service")]
public class Service
{
    [Key]
    [Column("service_id")]
    public int ServiceId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("name")]
    public string Name { get; set; } = null!;

    [Column("base_fee", TypeName = "decimal(10,2)")]
    public decimal BaseFee { get; set; }

    public ICollection<VisitService> VisitServices { get; set; } = new List<VisitService>();
}
