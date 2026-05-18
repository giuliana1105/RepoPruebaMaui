using SQLite;

namespace MauiPrueba.Models;

public class Vehiculo
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Marca { get; set; }
    
    public string Modelo { get; set; }
    
    public string Placa { get; set; }
}
