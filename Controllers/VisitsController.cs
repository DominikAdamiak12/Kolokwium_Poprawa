using System.ComponentModel.Design;
using Kolokwium_Poprawa.Data;
using Kolokwium_Poprawa.DTOs;
using Kolokwium_Poprawa.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Kolokwium_Poprawa.Controllers;

[ApiController]
[Route("api/visits")]
public class VisitsController : ControllerBase
{
    private readonly DatabaseContext _context;

    public VisitsController(DatabaseContext context)
    {
        _context = context;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetVisit(int id)
    {
        var visit = await _context.Visits
            .Include(v => v.Client)
            .Include(v => v.Mechanic)
            .Include(v => v.VisitServices)
                .ThenInclude(vs => vs.Service)
            .FirstOrDefaultAsync(v => v.VisitId == id);

        if (visit is null)
            return NotFound($"Visit with id {id} was not found.");
        
        var result = new VisitGetDto
        {
            Date = visit.Date,
            Client = new VisitClientDto
            {
                FirstName = visit.Client.FirstName,
                LastName = visit.Client.LastName,
                DateOfBirth = visit.Client.DateOfBirth
            },
            Mechanic = new VisitMechanicDto
            {
                MechanicId = visit.Mechanic.MechanicId,
                LicenceNumber = visit.Mechanic.LicenceNumber
            },
            VisitServices = visit.VisitServices.Select(vs => new VisitServiceGetDto
            {
                Name = vs.Service.Name,
                ServiceFee = vs.ServiceFee
            }).ToList()
        };

        return Ok(result);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateVisit([FromBody] CreateVisitDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var client = await _context.Clients.FindAsync(dto.ClientId);
        if (client is null)
            return BadRequest($"Client with id {dto.ClientId} does not exist.");

        var mechanic = await _context.Mechanics
            .FirstOrDefaultAsync(m => m.LicenceNumber == dto.MechanicLicenceNumber);
        if (mechanic is null)
            return BadRequest($"Mechanic with licence number {dto.MechanicLicenceNumber} does not exist.");

        var serviceNames = dto.Services.Select(s => s.ServiceName).ToList();
        var services = await _context.Services
            .Where(s => serviceNames.Contains(s.Name))
            .ToListAsync();

        foreach (var requested in dto.Services)
        {
            if (services.All(s => s.Name != requested.ServiceName))
                return BadRequest($"Service with name '{requested.ServiceName}' does not exist.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var visit = new Visit
            {
                ClientId = client.ClientId,
                MechanicId = mechanic.MechanicId,
                Date = DateTime.Now
            };
            _context.Visits.Add(visit);
            await _context.SaveChangesAsync();

            foreach (var requested in dto.Services)
            {
                var service = services.First(s => s.Name == requested.ServiceName);
                _context.VisitServices.Add(new VisitService
                {
                    VisitId = visit.VisitId,
                    ServiceId = service.ServiceId,
                    ServiceFee = requested.ServiceFee
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return CreatedAtAction(nameof(GetVisit), new { id = visit.VisitId }, null);
        }
        catch
        {
            await transaction.RollbackAsync();
            return StatusCode(500, "An error occurred while creating the visit.");
        }
    }
}