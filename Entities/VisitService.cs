using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium_Poprawa.Entities;

[Table("Visit_Service")]
public class VisitService
{
    [Column("visit_id")]
    public int VisitId { get; set; }

    [Column("service_id")]
    public int ServiceId { get; set; }

    [Column("service_fee", TypeName = "decimal(10,2)")]
    public decimal ServiceFee { get; set; }

    [ForeignKey(nameof(VisitId))]
    public Visit Visit { get; set; } = null!;

    [ForeignKey(nameof(ServiceId))]
    public Service Service { get; set; } = null!;
    
}
