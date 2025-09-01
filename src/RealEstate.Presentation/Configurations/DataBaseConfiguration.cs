using Microsoft.EntityFrameworkCore;
using RealEstate.Infrastructure;

namespace RealEstate.Presentation.Configurations;

public static class DataBaseConfiguration
{
    public static void Configuration(this WebApplicationBuilder builder)
    {
        var MSConnectionString = builder.Configuration.GetConnectionString("MSDataBaseConnection");

        builder.Services.AddDbContext<AppDbContext>(options =>
          options.UseSqlServer(MSConnectionString));
    }
}
