using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs;

// GET api/pcs
public class PcGetAllDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
}

// GET api/pcs/{id}/components
public class PcComponentsDto
{
    public int PCId { get; set; }
    public string PCName { get; set; } = string.Empty;
    public List<ComponentItemDto> Components { get; set; } = [];
}

// idk how to name that
public class ComponentItemDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string ManufacturerName { get; set; } = string.Empty;
    public string ComponentTypeName { get; set; } = string.Empty;
    public int Amount { get; set; }
}

// POST / PUT request 
public class PcUpsertDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
}

// POST / PUT response 
public class PcResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
}