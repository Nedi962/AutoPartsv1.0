namespace AutoParts.Models
{
    public class Part
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Article { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public string EngineType { get; set; }
        public string ImagePath { get; set; }
        public string Analogs { get; set; }
    }
}
