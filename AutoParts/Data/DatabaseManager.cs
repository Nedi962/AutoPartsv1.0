using AutoParts.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows;
using System.Linq;

namespace AutoParts.Data
{
    public static class DatabaseManager
    {
        private static string connectionString = "Data Source=AutoParts.db;Version=3;";

        public static List<Car> GetCars()
        {
            var cars = new List<Car>();

            try
            {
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

                MessageBox.Show($"Загружено автомобилей: {cars.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки автомобилей: {ex.Message}");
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

        public static void InitializeCarDetails()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                // Создаем таблицу CarDetails если её нет
                string createTable = @"
            CREATE TABLE IF NOT EXISTS CarDetails (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CarId INTEGER NOT NULL,
                Country TEXT,
                CarClass TEXT,
                Doors INTEGER,
                Seats INTEGER,
                Steering TEXT,
                Length INTEGER,
                Width INTEGER,
                Height INTEGER,
                Wheelbase INTEGER,
                GroundClearance INTEGER,
                MaxSpeed INTEGER,
                Acceleration REAL,
                FuelConsumption TEXT,
                FuelType TEXT,
                EcoClass TEXT,
                EngineType TEXT,
                EnginePosition TEXT,
                EngineVolume INTEGER,
                Aspiration TEXT,
                HorsePower INTEGER,
                Torque INTEGER,
                FOREIGN KEY (CarId) REFERENCES Cars (Id)
            );";

                new SQLiteCommand(createTable, connection).ExecuteNonQuery();

                // Проверяем, есть ли данные
                string checkQuery = "SELECT COUNT(*) FROM CarDetails;";
                int count = Convert.ToInt32(new SQLiteCommand(checkQuery, connection).ExecuteScalar());

                if (count == 0)
                {
                    // Добавляем детальную информацию для существующих автомобилей
                    string insertDetails = @"
                INSERT INTO CarDetails (
                    CarId, Country, CarClass, Doors, Seats, Steering,
                    Length, Width, Height, Wheelbase, GroundClearance,
                    MaxSpeed, Acceleration, FuelConsumption, FuelType, EcoClass,
                    EngineType, EnginePosition, EngineVolume, Aspiration, HorsePower, Torque
                ) VALUES
                -- Mercedes G63
                (1, 'Германия', 'J', 5, 5, 'Левый',
                 4873, 1984, 1971, 2890, 244,
                 220, 4.3, '15.7 л/100км', 'АИ-95', 'Euro 6',
                 'Бензиновый', 'Переднее, продольное', 3982, 'Турбонаддув', 585, 850),
                
                -- Mercedes CLA 250
                (2, 'Германия', 'C', 4, 5, 'Левый',
                 4695, 1830, 1440, 2729, 110,
                 250, 6.3, '7.1 л/100км', 'АИ-95', 'Euro 6',
                 'Бензиновый', 'Переднее, поперечное', 1991, 'Турбонаддув', 224, 350),
                
                -- BMW X5
                (3, 'Германия', 'J', 5, 5, 'Левый',
                 4930, 2004, 1776, 2975, 214,
                 245, 5.5, '10.2 л/100км', 'АИ-95', 'Euro 6',
                 'Бензиновый', 'Переднее, продольное', 2998, 'Турбонаддув', 340, 450),
                
                -- BMW 3 Series
                (4, 'Германия', 'D', 4, 5, 'Левый',
                 4713, 1827, 1440, 2851, 140,
                 250, 5.8, '7.5 л/100км', 'АИ-95', 'Euro 6',
                 'Бензиновый', 'Переднее, продольное', 1998, 'Турбонаддув', 258, 400),
                
                -- Land Rover Range Rover Sport
                (5, 'Великобритания', 'J', 5, 5, 'Левый',
                 4946, 2047, 1820, 2997, 281,
                 225, 6.2, '11.3 л/100км', 'АИ-95', 'Euro 6',
                 'Бензиновый', 'Переднее, продольное', 2996, 'Турбонаддув', 360, 495),
                
                -- Land Rover Evoque
                (6, 'Великобритания', 'J', 5, 5, 'Левый',
                 4371, 1904, 1649, 2681, 212,
                 230, 7.5, '8.7 л/100км', 'АИ-95', 'Euro 6',
                 'Бензиновый', 'Переднее, поперечное', 1997, 'Турбонаддув', 249, 365);";

                    new SQLiteCommand(insertDetails, connection).ExecuteNonQuery();
                }
            }
        }

        public static CarDetail GetCarDetail(int carId)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM CarDetails WHERE CarId = @CarId;";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CarId", carId);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new CarDetail
                            {
                                Id = reader.GetInt32(0),
                                CarId = reader.GetInt32(1),
                                Country = reader.IsDBNull(2) ? "Германия" : reader.GetString(2),
                                CarClass = reader.IsDBNull(3) ? "J" : reader.GetString(3),
                                Doors = reader.IsDBNull(4) ? 5 : reader.GetInt32(4),
                                Seats = reader.IsDBNull(5) ? 5 : reader.GetInt32(5),
                                Steering = reader.IsDBNull(6) ? "Левый" : reader.GetString(6),
                                Length = reader.IsDBNull(7) ? 0 : reader.GetInt32(7),
                                Width = reader.IsDBNull(8) ? 0 : reader.GetInt32(8),
                                Height = reader.IsDBNull(9) ? 0 : reader.GetInt32(9),
                                Wheelbase = reader.IsDBNull(10) ? 0 : reader.GetInt32(10),
                                GroundClearance = reader.IsDBNull(11) ? 0 : reader.GetInt32(11),
                                MaxSpeed = reader.IsDBNull(12) ? 0 : reader.GetInt32(12),
                                Acceleration = reader.IsDBNull(13) ? 0 : reader.GetDouble(13),
                                FuelConsumption = reader.IsDBNull(14) ? "" : reader.GetString(14),
                                FuelType = reader.IsDBNull(15) ? "" : reader.GetString(15),
                                EcoClass = reader.IsDBNull(16) ? "" : reader.GetString(16),
                                EngineType = reader.IsDBNull(17) ? "" : reader.GetString(17),
                                EnginePosition = reader.IsDBNull(18) ? "" : reader.GetString(18),
                                EngineVolume = reader.IsDBNull(19) ? 0 : reader.GetInt32(19),
                                Aspiration = reader.IsDBNull(20) ? "" : reader.GetString(20),
                                HorsePower = reader.IsDBNull(21) ? 0 : reader.GetInt32(21),
                                Torque = reader.IsDBNull(22) ? 0 : reader.GetInt32(22)
                            };
                        }
                    }
                }
            }
            return null;
        }

        public static List<PartWithCar> GetAllPartsWithCars()
        {
            var parts = new List<PartWithCar>();

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string query = @"
            SELECT 
                p.*,
                c.Brand,
                c.Model,
                c.Generation
            FROM Parts p
            INNER JOIN CarParts cp ON p.Id = cp.PartId
            INNER JOIN Cars c ON cp.CarId = c.Id
            ORDER BY c.Brand, c.Model, p.Category, p.Name;";

                using (var command = new SQLiteCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            parts.Add(new PartWithCar
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Article = reader.GetString(2),
                                Category = reader.GetString(3),
                                Price = reader.GetDecimal(4),
                                ImagePath = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                Analogs = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                CarBrand = reader.GetString(7),
                                CarModel = reader.GetString(8),
                                CarGeneration = reader.GetString(9)
                            });
                        }
                    }
                }
            }

            return parts;
        }
    }
}