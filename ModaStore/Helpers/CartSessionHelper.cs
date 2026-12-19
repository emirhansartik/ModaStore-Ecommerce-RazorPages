using System.Text.Json;
using ModaStore.Models;

namespace ModaStore.Helpers;

public static class CartSessionHelper
{
    public const string CartSessionKey = "ModaStore_Cart";

    public static List<CartItem> GetCart(this ISession session)
    {
        var json = session.GetString(CartSessionKey);
        if (string.IsNullOrWhiteSpace(json))
            return new List<CartItem>();

        return JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
    }

    public static void SaveCart(this ISession session, List<CartItem> cart)
    {
        if (cart.Count == 0)
        {
            session.Remove(CartSessionKey);
            return;
        }

        var json = JsonSerializer.Serialize(cart);
        session.SetString(CartSessionKey, json);
    }

    public static void ClearCart(this ISession session)
    {
        session.Remove(CartSessionKey);
    }

    public static int GetCartItemCount(this ISession session)
    {
        return session.GetCart().Sum(item => item.Quantity);
    }
}