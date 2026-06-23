namespace BarbieShopApp.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = null!;
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}