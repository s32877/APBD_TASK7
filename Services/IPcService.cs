using WebApplication1.DTOs;

namespace WebApplication1.Services;

public interface IPcService
{
    Task<IEnumerable<PcGetAllDto>> GetAllAsync();
    Task<PcComponentsDto?> GetComponentsAsync(int id);
    Task<PcResponseDto> CreateAsync(PcUpsertDto dto);
    Task<PcResponseDto?> UpdateAsync(int id, PcUpsertDto dto);
    Task<bool> DeleteAsync(int id);
}