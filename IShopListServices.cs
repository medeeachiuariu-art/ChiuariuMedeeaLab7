using ChiuariuMedeeaLab7.Models;

namespace ChiuariuMedeeaLab7.Data;

public interface IShopListService
{
    Task<List<ShopList>> GetShopListsAsync();
    Task SaveShopListAsync(ShopList slist);
    Task DeleteShopListAsync(ShopList slist);
    Task<List<ShopList>> SearchShopListsAsync(string text);
}