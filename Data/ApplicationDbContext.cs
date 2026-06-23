using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BarbieShopApp.Models;

namespace BarbieShopApp.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<AdBlock> AdBlocks { get; set; }
    public DbSet<ContactMessage> ContactMessages { get; set; }
    public virtual DbSet<Category> Categories { get; set; } = null!;
    public virtual DbSet<User> UserEntities { get; set; } = null!; 
    public virtual DbSet<Order> Orders { get; set; } = null!;
}
