using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FoodOrderApp;

public class User
{
    public string Username { get; set; }
    public string Password { get; set; }
}

public class FoodItem
{
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
}

public class CartItem
{
    public FoodItem Food { get; set; }
    public int Qty { get; set; }
    public decimal Total => Food.Price * Qty;
    public override string ToString() => $"{Food.Name} x{Qty} = {Total:N0}₮";
}

public static class UserStore
{
    private static readonly string path =
        Path.Combine(AppContext.BaseDirectory, "users.json");

    public static string Hash(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    public static List<User> Load()
    {
        if (!File.Exists(path))
        {
            var defaultList = new List<User>
            {
                new User { Username = "admin", Password = Hash("1234") }
            };
            Save(defaultList);
            return defaultList;
        }
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
    }

    public static void Save(List<User> users)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(path, JsonSerializer.Serialize(users, options));
    }
}
