using AutoParts.Models;
using System.Collections.Generic;
using System.Data.SQLite;

namespace AutoParts.Data
{
    public static class DatabaseManager
    {
        private static string connectionString = "Data Source=AutoParts.db;Version=3;";

        public static List<Car> GetCars()
        {
            var cars = new List<Car>();

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Cars;";
                using (var command = new SQLiteCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cars.Add(new Car
                            {
                                Id = reader.GetInt32(0),
                                Brand = reader.GetString(1),
                                Model = reader.GetString(2),
                                BodyType = reader.GetString(3),
                                Generation = reader.GetString(4),
                                ImagePath = reader.IsDBNull(5) ? "" : reader.GetString(5)
                            });
                        }
                    }
                }
            }

            return cars;
        }

        public static List<Part> GetPartsByCarId(int carId)
        {
            var parts = new List<Part>();

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT p.*
                    FROM Parts p
                    INNER JOIN CarParts cp ON p.Id = cp.PartId
                    WHERE cp.CarId = @CarId;";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CarId", carId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            parts.Add(new Part
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Article = reader.GetString(2),
                                Category = reader.GetString(3),
                                Price = reader.GetDecimal(4),
                                ImagePath = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                Analogs = reader.IsDBNull(6) ? "" : reader.GetString(6)
                            });
                        }
                    }
                }
            }

            return parts;
        }
    }
}
