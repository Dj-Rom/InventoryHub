using Microsoft.AspNetCore.SignalR.Client;
using InventoryHub.Shared;

namespace InventoryHub.Client.Services;

public class SignalRService : IAsyncDisposable
{
    private HubConnection? _hubConnection;
    private readonly string _hubUrl;

    public event Action<IEnumerable<Product>>? OnProductsReceived;
    public event Action<Product>? OnProductAdded;
    public event Action<Product>? OnProductUpdated;
    public event Action<int>? OnProductDeleted;
    public event Action<StatsResponse>? OnStatsUpdated;

    public SignalRService(IConfiguration config)
    {
        _hubUrl = "https://localhost:7190/inventoryHub";
    }

    public async Task StartAsync()
    {
        if (_hubConnection != null && _hubConnection.State == HubConnectionState.Connected)
            return;

        _hubConnection = new HubConnectionBuilder()
            .WithUrl(_hubUrl)
            .WithAutomaticReconnect()
            .Build();

        _hubConnection.On<IEnumerable<Product>>("ProductsReceived", products =>
        {
            OnProductsReceived?.Invoke(products);
        });

        _hubConnection.On<Product>("ProductAdded", product =>
        {
            OnProductAdded?.Invoke(product);
        });

        _hubConnection.On<Product>("ProductUpdated", product =>
        {
            OnProductUpdated?.Invoke(product);
        });

        _hubConnection.On<int>("ProductDeleted", id =>
        {
            OnProductDeleted?.Invoke(id);
        });

        _hubConnection.On<StatsResponse>("StatsUpdated", stats =>
        {
            OnStatsUpdated?.Invoke(stats);
        });

        await _hubConnection.StartAsync();
    }

    public async Task GetAllProducts()
    {
        if (_hubConnection?.State == HubConnectionState.Connected)
            await _hubConnection.InvokeAsync("GetAllProducts");
    }

    public async Task AddProduct(ProductCreateDto product)
    {
        if (_hubConnection?.State == HubConnectionState.Connected)
            await _hubConnection.InvokeAsync("AddProduct", product);
    }

    public async Task UpdateProduct(int id, ProductUpdateDto product)
    {
        if (_hubConnection?.State == HubConnectionState.Connected)
            await _hubConnection.InvokeAsync("UpdateProduct", id, product);
    }

    public async Task DeleteProduct(int id)
    {
        if (_hubConnection?.State == HubConnectionState.Connected)
            await _hubConnection.InvokeAsync("DeleteProduct", id);
    }

    public async ValueTask DisposeAsync()
    {
        if (_hubConnection != null)
        {
            await _hubConnection.DisposeAsync();
        }
    }
}