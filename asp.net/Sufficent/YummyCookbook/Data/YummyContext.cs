using Microsoft.EntityFrameworkCore;
using YummyCookbook.Models;

namespace YummyCookbook.Data;

public class YummyContext : DbContext
{
    public YummyContext(DbContextOptions<YummyContext> options)
        : base(options)
    {
    }

    public DbSet<Recipe> Recipes { get; set; } = default!;
}