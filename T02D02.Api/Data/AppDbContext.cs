using Microsoft.EntityFrameworkCore;
using T02D02.Api.Models; // ← добавь эту строку

namespace T02D02.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Order> Orders { get; set; } // ← добавь эту строку
}