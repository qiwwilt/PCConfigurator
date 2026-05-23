namespace PCConfiguratorAPI.DTOs;

public class CreateBuildDto
{
    public int CPUId { get; set; }
    public int GPUId { get; set; }
    public int RAMId { get; set; }
    public int StorageId { get; set; }
}

public class BuildWithLinksResponseDto
{
    public int Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public ComponentWithLinksDto CPU { get; set; } = new();
    public ComponentWithLinksDto GPU { get; set; } = new();
    public ComponentWithLinksDto RAM { get; set; } = new();
    public ComponentWithLinksDto Storage { get; set; } = new();
}

public class ComponentWithLinksDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public Dictionary<string, string> MarketplaceLinks { get; set; } = new();
}