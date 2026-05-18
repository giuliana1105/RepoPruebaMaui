using SQLite;

namespace MauiPrueba.Models;

public class Item
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; }
    
    public string Description { get; set; }
}
