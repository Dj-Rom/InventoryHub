using Microsoft.AspNetCore.SignalR;
using InventoryHub.Shared;

namespace InventoryHub.Server.Hubs;

public class InventoryHub : Hub
{
    private readonly ProductService _productService;

    public InventoryHub(ProductService productService)
    {
        _productService = productService;
    }

    public async Task GetAllProducts()
    {
        var products = _productService.GetAll();
        await Clients.Caller.SendAsync("ProductsReceived", products);
    }

    public async Task AddProduct(ProductCreateDto product)
    {
        var newProduct = _productService.Add(product);
        await Clients.All.SendAsync("ProductAdded", newProduct);
        await SendStatsUpdate();
    }

    public async Task UpdateProduct(int id, ProductUpdateDto product)
    {
        var updated = _productService.Update(id, product);
        if (updated != null)
        {
            await Clients.All.SendAsync("ProductUpdated", updated);
            await SendStatsUpdate();
        }
    }

    public async Task DeleteProduct(int id)
    {
        var deleted = _productService.Delete(id);
        if (deleted)
        {
            await Clients.All.SendAsync("ProductDeleted", id);
            await SendStatsUpdate();
        }
    }

    private async Task SendStatsUpdate()
    {
        var stats = _productService.GetStats();
        await Clients.All.SendAsync("StatsUpdated", stats);
    }

    public override async Task OnConnectedAsync()
    {
        await SendStatsUpdate();
        await base.OnConnectedAsync();
    }
}