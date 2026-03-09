namespace AutoParts.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string BodyType { get; set; }
        public string Generation { get; set; }
        public string ImagePath { get; set; }

        // Только getter, без setter
        public string FullName
        {
            get { return $"{Brand} {Model} ({BodyType}, {Generation})"; }
        }
    }
}