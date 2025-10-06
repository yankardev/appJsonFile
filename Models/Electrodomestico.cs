namespace appJsonFile.Models
{
    public class Electrodomestico
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public List<string> Etiquetas { get; set; }
        public string NotaInterna { get; set; }
    }
}
