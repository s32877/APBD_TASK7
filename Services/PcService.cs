using Microsoft.EntityFrameworkCore;
using WebApplication1.DTOs;
using WebApplication1.Infrastructure;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class PcService : IPcService
{
    private readonly ApplicationDbContext _context;

    public PcService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PcGetAllDto>> GetAllAsync()
    {
        return await _context.PCs
            .Select(pc => new PcGetAllDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync();
    }

    public async Task<PcComponentsDto?> GetComponentsAsync(int id)
    {
        var pc = await _context.PCs
            .Include(p => p.PCComponents)
                .ThenInclude(pcc => pcc.Component)
                    .ThenInclude(c => c.ComponentManufacturer)
            .Include(p => p.PCComponents)
                .ThenInclude(pcc => pcc.Component)
                    .ThenInclude(c => c.ComponentType)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pc is null)
            return null;

        return new PcComponentsDto
        {
            PCId = pc.Id,
            PCName = pc.Name,
            Components = pc.PCComponents.Select(pcc => new ComponentItemDto
            {
                Code = pcc.ComponentCode,
                Name = pcc.Component.Name,
                Description = pcc.Component.Description,
                ManufacturerName = pcc.Component.ComponentManufacturer.FullName,
                ComponentTypeName = pcc.Component.ComponentType.Name,
                Amount = pcc.Amount
            }).ToList()
        };
    }

    public async Task<PcResponseDto> CreateAsync(PcUpsertDto dto)
    {
        var pc = new PC
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();

        return MapToResponse(pc);
    }

    public async Task<PcResponseDto?> UpdateAsync(int id, PcUpsertDto dto)
    {
        var pc = await _context.PCs.FindAsync(id);

        if (pc is null)
            return null;

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _context.SaveChangesAsync();

        return MapToResponse(pc);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await _context.PCs.FindAsync(id);

        if (pc is null)
            return false;

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();

        return true;
    }

    private static PcResponseDto MapToResponse(PC pc) => new()
    {
        Id = pc.Id,
        Name = pc.Name,
        Weight = pc.Weight,
        Warranty = pc.Warranty,
        CreatedAt = pc.CreatedAt,
        Stock = pc.Stock
    };
}