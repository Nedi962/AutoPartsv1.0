namespace AutoParts.Models
{
    public class CarDetail
    {
        public int Id { get; set; }
        public int CarId { get; set; }

        // Общая информация
        public string Country { get; set; } = "Германия";
        public string CarClass { get; set; } = "J";
        public int Doors { get; set; } = 5;
        public int Seats { get; set; } = 5;
        public string Steering { get; set; } = "Левый";

        // Размеры
        public int Length { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int Wheelbase { get; set; }
        public int GroundClearance { get; set; }

        // Эксплуатационные показатели
        public int MaxSpeed { get; set; }
        public double Acceleration { get; set; }
        public string FuelConsumption { get; set; }
        public string FuelType { get; set; }
        public string EcoClass { get; set; }

        // Двигатель
        public string EngineType { get; set; }
        public string EnginePosition { get; set; }
        public int EngineVolume { get; set; }
        public string Aspiration { get; set; }
        public int HorsePower { get; set; }
        public int Torque { get; set; }
    }
}