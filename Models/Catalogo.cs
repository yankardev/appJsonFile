namespace appJsonFile.Models
{
    public class Catalogo
    {
        public DateTime FechaCreacion { get; set; }
        public List<Electrodomestico> ElectrodomesticosList { get; set; } = new();
    }
}
