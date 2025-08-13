using Microsoft.EntityFrameworkCore;
using EF.CompareOrderList;
using EF.ToggleGroupList;

namespace EF.AppDbContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<CompareOrderListData> CompareOrderList { get; set; }
        public DbSet<ToggleGroupData> ToggleGroup { get; set; }
    }
}