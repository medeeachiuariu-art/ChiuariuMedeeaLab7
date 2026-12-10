using ChiuariuMedeeaLab7.Data;
using ChiuariuMedeeaLab7.Models;

namespace ChiuariuMedeeaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    // Reîncarcă listele de fiecare dată când pagina devine vizibilă.
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        string text = searchBar.Text ?? string.Empty;

        collectionView.ItemsSource = string.IsNullOrEmpty(text)
            ? await database.GetShopListsAsync()
            : await database.SearchShopListsAsync(text);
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

        // Permite selectarea aceleiași liste din nou.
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
        string text = e.NewTextValue ?? string.Empty;

        collectionView.ItemsSource = string.IsNullOrEmpty(text)
            ? await database.GetShopListsAsync()
            : await database.SearchShopListsAsync(text);
    }
}