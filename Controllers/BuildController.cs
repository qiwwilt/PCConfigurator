using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PCConfiguratorAPI.Data;
using PCConfiguratorAPI.DTOs;
using PCConfiguratorAPI.Models;
using System.Security.Claims;

namespace PCConfiguratorAPI.Controllers;

[ApiController]
[Route("api/build")]
public class BuildController : ControllerBase
{
    private readonly AppDbContext _context;

    public BuildController(AppDbContext context)
    {
        _context = context;
    }

    private Dictionary<string, string> GetMarketplaceLinks(string componentName)
    {
        var encodedName = Uri.EscapeDataString(componentName);
        return new Dictionary<string, string>
        {
            { "DNS", $"https://www.dns-shop.ru/search/?q={encodedName}" },
            { "Citilink", $"https://www.citilink.ru/search/?text={encodedName}" },
            { "Ozon", $"https://www.ozon.ru/search/?text={encodedName}" },
            { "YandexMarket", $"https://market.yandex.ru/search?text={encodedName}" }
        };
    }

    [HttpGet("components")]
    [AllowAnonymous]
    public async Task<IActionResult> GetComponents()
    {
        var components = await _context.Components.ToListAsync();
        return Ok(components);
    }

    [HttpGet("components/{type}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetComponentsByType(string type)
    {
        var components = await _context.Components.Where(c => c.Type == type).ToListAsync();
        return Ok(components);
    }

    [HttpPost("create")]
    [Authorize]
    public async Task<IActionResult> CreateBuild(CreateBuildDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        
        var cpu = await _context.Components.FindAsync(dto.CPUId);
        var gpu = await _context.Components.FindAsync(dto.GPUId);
        var ram = await _context.Components.FindAsync(dto.RAMId);
        var storage = await _context.Components.FindAsync(dto.StorageId);

        if (cpu == null || gpu == null || ram == null || storage == null)
            return BadRequest(new { message = "Комплектующие не найдены" });

        if (cpu.Stock < 1 || gpu.Stock < 1 || ram.Stock < 1 || storage.Stock < 1)
            return BadRequest(new { message = "Нет на складе" });

        cpu.Stock--;
        gpu.Stock--;
        ram.Stock--;
        storage.Stock--;

        var totalPrice = cpu.Price + gpu.Price + ram.Price + storage.Price;

        var build = new PCBuild
        {
            UserId = userId,
            CPUId = dto.CPUId,
            GPUId = dto.GPUId,
            RAMId = dto.RAMId,
            StorageId = dto.StorageId,
            TotalPrice = totalPrice,
            CreatedAt = DateTime.UtcNow
        };

        _context.PCBuilds.Add(build);
        await _context.SaveChangesAsync();

        var response = new BuildWithLinksResponseDto
        {
            Id = build.Id,
            Message = "Сборка успешно создана",
            TotalPrice = totalPrice,
            CPU = new ComponentWithLinksDto
            {
                Id = cpu.Id,
                Name = cpu.Name,
                Price = cpu.Price,
                MarketplaceLinks = GetMarketplaceLinks(cpu.Name)
            },
            GPU = new ComponentWithLinksDto
            {
                Id = gpu.Id,
                Name = gpu.Name,
                Price = gpu.Price,
                MarketplaceLinks = GetMarketplaceLinks(gpu.Name)
            },
            RAM = new ComponentWithLinksDto
            {
                Id = ram.Id,
                Name = ram.Name,
                Price = ram.Price,
                MarketplaceLinks = GetMarketplaceLinks(ram.Name)
            },
            Storage = new ComponentWithLinksDto
            {
                Id = storage.Id,
                Name = storage.Name,
                Price = storage.Price,
                MarketplaceLinks = GetMarketplaceLinks(storage.Name)
            }
        };
return Ok(response);
    }

    [HttpGet("my")]
    [Authorize]
    public async Task<IActionResult> GetMyBuilds()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var builds = await _context.PCBuilds
            .Include(b => b.CPU)
            .Include(b => b.GPU)
            .Include(b => b.RAM)
            .Include(b => b.Storage)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
        
        return Ok(builds);
    }
}