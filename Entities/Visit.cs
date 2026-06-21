using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium_Poprawa.Entities;

[Table("Visit")]
public class Visit
{
    [Key]
    [Column("visit_id")]
    public int VisitId { get; set; }

    [Column("client_id")]
    public int ClientId { get; set; }

    [Column("mechanic_id")]
    public int MechanicId { get; set; }

    [Column("date")]
    public DateTime Date { get; set; }

    [ForeignKey(nameof(ClientId))]
    public Client Client { get; set; } = null!;

    [ForeignKey(nameof(MechanicId))]
    public Mechanic Mechanic { get; set; } = null!;

    public ICollection<VisitService> VisitServices { get; set; } = new List<VisitService>();
}
