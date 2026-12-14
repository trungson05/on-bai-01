using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class on_bai_01Context(DbContextOptions<on_bai_01Context> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<on_bai_01.Models.Product> Product { get; set; } = default!;
}
