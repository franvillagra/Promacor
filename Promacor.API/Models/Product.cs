namespace Promacor.API.Models;

public class Product
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public required string Categoria { get; set; }
    public decimal Precio { get; set; }
    public required string Descripcion { get; set; }
    public required string Imagen { get; set; }
    public bool Stock { get; set; } = true;
}
