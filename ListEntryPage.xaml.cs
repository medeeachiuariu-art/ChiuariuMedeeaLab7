using ChiuariuMedeeaLab7.Data;
using ChiuariuMedeeaLab7.Models;

namespace ChiuariuMedeeaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadShopListsAsync();
    }

    async Task LoadShopListsAsync()
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync(
                "Fără conexiune",
                "Verificați conexiunea la internet.",
                "OK");

            return;
        }

        try
        {
            string text = searchBar.Text ?? string.Empty;

            collectionView.ItemsSource = string.IsNullOrEmpty(text)
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(text);
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync(
                "Eroare",
                $"Listele nu au putut fi încărcate: {ex.Message}",
                "OK");
        }
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = new ShopList()
            });
    }

    async void OnSelectionChanged(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(
            nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = slist
            });
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await LoadShopListsAsync();
    }
    async void OnRefreshing(object? sender, EventArgs e)
    {
        try
        {
            await LoadShopListsAsync();
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
    }
}