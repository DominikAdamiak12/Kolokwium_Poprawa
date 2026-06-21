using System.ComponentModel.DataAnnotations;

namespace Kolokwium_Poprawa.DTOs;

public class CreateVisitDto
{
    [Required]
    public int ClientId { get; set; }

    [Required]
    [MaxLength(14)]
    public string MechanicLicenceNumber { get; set; } = null!;

    [Required]
    [MinLength(1)]
    public List<CreateVisitServiceDto> Services { get; set; } = new();
}

public class CreateVisitServiceDto
{
    [Required]
    [MaxLength(100)]
    public string ServiceName { get; set; } = null!;

    [Range(0, double.MaxValue)]
    public decimal ServiceFee { get; set; }
}
