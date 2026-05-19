using EventBookingSystem.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace EventBookingSystem.Web.Repositories;

public class EfRepository<T> : IRepository<T> where T : class
{
    private readonly IDbContextFactory<AppDbContext> dbFactory;

    public EfRepository(IDbContextFactory<AppDbContext> dbFactory)
    {
        this.dbFactory = dbFactory;
    }

    public async Task<List<T>> GetAllAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Set<T>().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Set<T>().FindAsync(id);
    }

    public async Task AddAsync(T entity)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        db.Set<T>().Add(entity);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(T entity)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        db.Set<T>().Update(entity);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        db.Set<T>().Remove(entity);
        await db.SaveChangesAsync();
    }
}
