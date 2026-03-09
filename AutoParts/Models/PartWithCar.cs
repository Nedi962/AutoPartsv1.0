namespace AutoParts.Models
{
    public class PartWithCar : Part
    {
        public string CarBrand { get; set; }
        public string CarModel { get; set; }
        public string CarGeneration { get; set; }

        public string CarFullName => $"{CarBrand} {CarModel} ({CarGeneration})";
    }
}