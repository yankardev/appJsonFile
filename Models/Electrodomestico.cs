namespace appJsonFile.Models
{
    public class Electrodomestico
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Price { get; set; }
        public List<string> etiquetas { get; set; }
        public string? notaInterna { get; set; }
    }
}
