namespace ShazamClone.Contexts;

using Microsoft.EntityFrameworkCore;
using ShazamClone.Models.Entities;

public class DatabaseContext : DbContext
{
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

    public DbSet<FingerprintEntity> FingerprintEntities => Set<FingerprintEntity>();
    public DbSet<CoupleEntity> CoupleEntities => Set<CoupleEntity>();
    public DbSet<SongEntity> SongEntities => Set<SongEntity>();
}
