namespace PCConfiguratorAPI.Models;

public class PCBuild
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int CPUId { get; set; }
    public int GPUId { get; set; }
    public int RAMId { get; set; }
    public int StorageId { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public Component? CPU { get; set; }
    public Component? GPU { get; set; }
    public Component? RAM { get; set; }
    public Component? Storage { get; set; }
}