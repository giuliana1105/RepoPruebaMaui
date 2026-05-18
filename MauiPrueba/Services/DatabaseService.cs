using SQLite;
using MauiPrueba.Models;

namespace MauiPrueba.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection _database;
    private readonly string _dbPath;

    public DatabaseService()
    {
        _dbPath = Path.Combine(FileSystem.AppDataDirectory, "MauiPrueba.db3");
    }

    private async Task InitAsync()
    {
        if (_database is not null)
            return;

        _database = new SQLiteAsyncConnection(_dbPath);
        await _database.CreateTableAsync<Vehiculo>();
    }

    public async Task<List<Vehiculo>> GetItemsAsync()
    {
        await InitAsync();
        return await _database.Table<Vehiculo>().ToListAsync();
    }

    public async Task<Vehiculo> GetItemAsync(int id)
    {
        await InitAsync();
        return await _database.Table<Vehiculo>().Where(i => i.Id == id).FirstOrDefaultAsync();
    }

    public async Task<int> SaveItemAsync(Vehiculo item)
    {
        await InitAsync();
        if (item.Id != 0)
        {
            return await _database.UpdateAsync(item);
        }
        else
        {
            return await _database.InsertAsync(item);
        }
    }

    public async Task<int> DeleteItemAsync(Vehiculo item)
    {
        await InitAsync();
        return await _database.DeleteAsync(item);
    }
}
