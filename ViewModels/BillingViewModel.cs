using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using DemoApp.Models;

namespace DemoApp.ViewModels;

public class BillingViewModel : INotifyPropertyChanged
{
    // Observable collection for UI
    public ObservableCollection<BillingItem> Items { get; } = new();

    private List<BillingItem> _allItems = new();
    private const int ChunkSize = 50;

    // Loading state
    private bool _isLoading = true;
    public bool IsLoading
    {
        get => _isLoading;
        set { _isLoading = value; OnPropertyChanged(nameof(IsLoading)); }
    }

    private string _loadingText = "Loading billing items...";
    public string LoadingText
    {
        get => _loadingText;
        set { _loadingText = value; OnPropertyChanged(nameof(LoadingText)); }
    }

    // Commands
    public ICommand LoadMoreCommand { get; }
    public ICommand RefreshCommand { get; }

    public BillingViewModel()
    {
        LoadMoreCommand = new Command(LoadMoreItems);
        RefreshCommand = new Command(async () => await RefreshAsync());

        // Start loading in background
        Task.Run(async () => await PreloadAsync());
    }

    private async Task PreloadAsync()
    {
        IsLoading = true;

        // 🔹 Simulate 15k items preload
        _allItems = await LoadDataAsync();

        // Load first chunk
        LoadMoreItems();

        IsLoading = false;
    }

    private void LoadMoreItems()
    {
        var nextChunk = _allItems.Skip(Items.Count).Take(ChunkSize);
        foreach (var item in nextChunk)
            Items.Add(item);
    }

    private async Task RefreshAsync()
    {
        Items.Clear();
        await PreloadAsync();
    }

    private Task<List<BillingItem>> LoadDataAsync()
    { 
        var list = new List<BillingItem>();
        string imageUrl = "https://thewhiskaddict.com/wp-content/uploads/2024/10/IMG_0979-scaled.jpg";


        for (int i = 1; i <= 15000; i++)
        {
            list.Add(new BillingItem
            {
                Name = $"Item {i}",
                Amount = i * 1.1m,
                Date = DateTime.Now.AddDays(-i),
                  ImageUrl = imageUrl // assign the same image to all items
            });
        }
        return Task.FromResult(list);
    }

    // INotifyPropertyChanged implementation
    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
