using MealsharpApi.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MealsharpApi.Data;

public class MealsharpDbContext : IdentityDbContext<ApplicationUser>
{
    public MealsharpDbContext(DbContextOptions<MealsharpDbContext> options)
        : base(options)
    {
    }
}
