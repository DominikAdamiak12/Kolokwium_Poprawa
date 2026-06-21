namespace Kolokwium_Poprawa.DTOs;

public class VisitGetDto
{
    public DateTime Date { get; set; }
    public VisitClientDto Client { get; set; } = null!;
    public VisitMechanicDto Mechanic { get; set; } = null!;
    public List<VisitServiceGetDto> VisitServices { get; set; } = new();
}

public class VisitClientDto
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
}

public class VisitMechanicDto
{
    public int MechanicId { get; set; }
    public string LicenceNumber { get; set; } = null!;
}

public class VisitServiceGetDto
{
    public string Name { get; set; } = null!;
    public decimal ServiceFee { get; set; }
}
