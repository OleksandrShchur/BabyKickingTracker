using BabyKickingTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BabyKickingTracker.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<DeviceEvent> DeviceEvents => Set<DeviceEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var deviceEvent = modelBuilder.Entity<DeviceEvent>();
        deviceEvent.ToTable("DeviceEvents");
        deviceEvent.HasKey(item => item.Id);
        deviceEvent.Property(item => item.Id).UseIdentityColumn();
        deviceEvent.Property(item => item.UserDeviceName).HasMaxLength(200).IsRequired();
        deviceEvent.Property(item => item.DateTime).HasColumnType("datetimeoffset(7)").IsRequired();
        deviceEvent.HasIndex(item => new { item.UserDeviceName, item.DateTime });
    }
}
