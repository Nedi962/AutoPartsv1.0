using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace AutoParts.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            if (!File.Exists("AutoParts.db"))
            {
                SQLiteConnection.CreateFile("AutoParts.db");
            }

            using (var connection = new SQLiteConnection("Data Source=AutoParts.db;Version=3;"))
            {
                connection.Open();

                // Создание таблиц
                string createCarsTable = @"
                    CREATE TABLE IF NOT EXISTS Cars (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Brand TEXT NOT NULL,
                        Model TEXT NOT NULL,
                        BodyType TEXT NOT NULL,
                        Generation TEXT NOT NULL,
                        ImagePath TEXT
                    );";

                string createPartsTable = @"
                    CREATE TABLE IF NOT EXISTS Parts (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Article TEXT NOT NULL,
                        Category TEXT NOT NULL,
                        Price REAL NOT NULL,
                        ImagePath TEXT,
                        Analogs TEXT
                    );";

                string createCarPartsTable = @"
                    CREATE TABLE IF NOT EXISTS CarParts (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        CarId INTEGER NOT NULL,
                        PartId INTEGER NOT NULL,
                        FOREIGN KEY (CarId) REFERENCES Cars (Id),
                        FOREIGN KEY (PartId) REFERENCES Parts (Id)
                    );";

                new SQLiteCommand(createCarsTable, connection).ExecuteNonQuery();
                new SQLiteCommand(createPartsTable, connection).ExecuteNonQuery();
                new SQLiteCommand(createCarPartsTable, connection).ExecuteNonQuery();

                // Проверка на наличие данных
                string checkCars = "SELECT COUNT(*) FROM Cars;";
                int carCount = Convert.ToInt32(new SQLiteCommand(checkCars, connection).ExecuteScalar());

                if (carCount == 0)
                {
                    // Добавление автомобилей
                    string insertCars = @"
                        INSERT INTO Cars (Brand, Model, BodyType, Generation, ImagePath)
                        VALUES
                        ('Mercedes', 'G63', 'SUV', '2018-2023', 'BMG63.jpg'),
                        ('Mercedes', 'CLA 250', 'Sedan', '2019-2024', 'MBCLA.jpg'),
                        ('BMW', 'X5', 'SUV', '2018-2023', 'BMWX5.jpg'),
                        ('BMW', '3 Series', 'Sedan', '2019-2024', 'BMW3S.jpg'),
                        ('Land Rover', 'Range Rover Sport', 'SUV', '2020-2023', 'LRS.jpg'),
                        ('Land Rover', 'Evoque', 'SUV', '2021-2024', 'LRE.jpg');";

                    new SQLiteCommand(insertCars, connection).ExecuteNonQuery();

                    // Добавление запчастей
                    string insertParts = @"
                        -- Mercedes G63 Parts
                        INSERT INTO Parts (Name, Article, Category, Price, ImagePath, Analogs)
                        VALUES
                        ('Воздушный фильтр', 'A0001700544', 'Двигатель', 2500, '', 'Mann C25003, Mahle LX1033'),
                        ('Масло', 'A0009898803', 'Двигатель', 6000, '', 'Mobil 1 0W-40, Castrol Edge 5W-40'),
                        ('Топливный фильтр', 'A0019897603', 'Двигатель', 3500, '', 'Mann WK6002, Bosch 0450905179'),
                        ('Ремень ГРМ', 'A0019896803', 'Двигатель', 12000, '', 'Contitech CT1137, Gates 5670XS'),
                        ('Свечи зажигания', 'A0001588203', 'Двигатель', 1800, '', 'NGK 97226, Bosch 0242235664'),
                        ('Тормозная жидкость', 'A0009892503', 'Тормозная система', 1200, '', 'DOT 4, Castrol React DOT4'),
                        ('Тормозные колодки', 'A0014200503', 'Тормозная система', 15000, '', 'Brembo P85012, ATE 13.0460-7307.2'),
                        ('Аккумулятор', 'A0009822803', 'Электрооборудование', 18000, '', 'Varta Blue Dynamic D59, Bosch S5A08'),
                        ('Антифриз', 'A0009890803', 'Охлаждение', 2000, '', 'CoolStream Premium, Sintec Luxe G12'),
                        ('Амортизаторы', 'A0049890203', 'Подвеска', 25000, '', 'Bilstein 24-186643, Monroe 37167'),
                        ('Датчик кислорода', 'A0049058303', 'Двигатель', 5000, '', 'Bosch 0258006537, NGK NTK 25077'),
                        ('Датчик температуры', 'A0029058603', 'Двигатель', 3000, '', 'Bosch 0261231028, Hella 6PT009407-341'),
                        ('Датчик ABS', 'A0059052703', 'Тормозная система', 6000, '', 'Bosch 0265004720, ATE 24.2203-0106.2'),

                        -- Mercedes CLA 250 Parts
                        ('Воздушный фильтр', 'A0011700544', 'Двигатель', 2000, '', 'Mann C25003, Mahle LX1033'),
                        ('Масло', 'A0009898804', 'Двигатель', 5000, '', 'Mobil 1 5W-30, Liqui Moly 5W-30'),
                        ('Топливный фильтр', 'A0019897604', 'Двигатель', 3000, '', 'Mann WK6002, Bosch 0450905179'),
                        ('Ремень ГРМ', 'A0019896804', 'Двигатель', 10000, '', 'Contitech CT1137, Gates 5670XS'),
                        ('Свечи зажигания', 'A0001588204', 'Двигатель', 1500, '', 'NGK 97226, Bosch 0242235664'),
                        ('Тормозная жидкость', 'A0009892504', 'Тормозная система', 1000, '', 'DOT 4, Castrol React DOT4'),
                        ('Тормозные колодки', 'A0014200504', 'Тормозная система', 12000, '', 'Brembo P85012, ATE 13.0460-7307.2'),
                        ('Аккумулятор', 'A0009822804', 'Электрооборудование', 15000, '', 'Varta Blue Dynamic D52, Bosch S5A05'),
                        ('Антифриз', 'A0009890804', 'Охлаждение', 1800, '', 'CoolStream Premium, Sintec Luxe G12'),
                        ('Амортизаторы', 'A0049890204', 'Подвеска', 20000, '', 'Bilstein 24-186643, Monroe 37167'),
                        ('Датчик кислорода', 'A0049058304', 'Двигатель', 4500, '', 'Bosch 0258006537, NGK NTK 25077'),
                        ('Датчик температуры', 'A0029058604', 'Двигатель', 2500, '', 'Bosch 0261231028, Hella 6PT009407-341'),
                        ('Датчик ABS', 'A0059052704', 'Тормозная система', 5500, '', 'Bosch 0265004720, ATE 24.2203-0106.2'),

                        -- BMW X5 Parts
                        ('Воздушный фильтр', '13717541699', 'Двигатель', 2200, '', 'Mann C25003, Mahle LX1033'),
                        ('Масло', '07510017125', 'Двигатель', 5500, '', 'Mobil 1 0W-40, Liqui Moly 5W-40'),
                        ('Топливный фильтр', '13327541699', 'Двигатель', 3200, '', 'Mann WK6002, Bosch 0450905179'),
                        ('Ремень ГРМ', '11317541699', 'Двигатель', 11000, '', 'Contitech CT1137, Gates 5670XS'),
                        ('Свечи зажигания', '12120037485', 'Двигатель', 1600, '', 'NGK 97226, Bosch 0242235664'),
                        ('Тормозная жидкость', '83192365941', 'Тормозная система', 1100, '', 'DOT 4, Castrol React DOT4'),
                        ('Тормозные колодки', '34216796829', 'Тормозная система', 13000, '', 'Brembo P85012, ATE 13.0460-7307.2'),
                        ('Аккумулятор', '61219385963', 'Электрооборудование', 16000, '', 'Varta Blue Dynamic D59, Bosch S5A08'),
                        ('Антифриз', '82141467704', 'Охлаждение', 1900, '', 'CoolStream Premium, Sintec Luxe G12'),
                        ('Амортизаторы', '31336772343', 'Подвеска', 22000, '', 'Bilstein 24-186643, Monroe 37167'),
                        ('Датчик кислорода', '11787541699', 'Двигатель', 5200, '', 'Bosch 0258006537, NGK NTK 25077'),
                        ('Датчик температуры', '13621741699', 'Двигатель', 2700, '', 'Bosch 0261231028, Hella 6PT009407-341'),
                        ('Датчик ABS', '34526783245', 'Тормозная система', 5700, '', 'Bosch 0265004720, ATE 24.2203-0106.2'),

                        -- BMW 3 Series Parts
                        ('Воздушный фильтр', '13721741699', 'Двигатель', 1900, '', 'Mann C25003, Mahle LX1033'),
                        ('Масло', '07510017126', 'Двигатель', 4800, '', 'Mobil 1 5W-30, Liqui Moly 5W-30'),
                        ('Топливный фильтр', '13307541699', 'Двигатель', 2800, '', 'Mann WK6002, Bosch 0450905179'),
                        ('Ремень ГРМ', '11367541699', 'Двигатель', 9500, '', 'Contitech CT1137, Gates 5670XS'),
                        ('Свечи зажигания', '12120037486', 'Двигатель', 1400, '', 'NGK 97226, Bosch 0242235664'),
                        ('Тормозная жидкость', '83192365942', 'Тормозная система', 900, '', 'DOT 4, Castrol React DOT4'),
                        ('Тормозные колодки', '34206796829', 'Тормозная система', 11000, '', 'Brembo P85012, ATE 13.0460-7307.2'),
                        ('Аккумулятор', '61219385964', 'Электрооборудование', 14000, '', 'Varta Blue Dynamic D52, Bosch S5A05'),
                        ('Антифриз', '82141467705', 'Охлаждение', 1700, '', 'CoolStream Premium, Sintec Luxe G12'),
                        ('Амортизаторы', '31306772343', 'Подвеска', 19000, '', 'Bilstein 24-186643, Monroe 37167'),
                        ('Датчик кислорода', '11780541699', 'Двигатель', 4700, '', 'Bosch 0258006537, NGK NTK 25077'),
                        ('Датчик температуры', '13620741699', 'Двигатель', 2400, '', 'Bosch 0261231028, Hella 6PT009407-341'),
                        ('Датчик ABS', '34506783245', 'Тормозная система', 5200, '', 'Bosch 0265004720, ATE 24.2203-0106.2'),

                        -- Land Rover Range Rover Sport Parts
                        ('Воздушный фильтр', 'LR025045', 'Двигатель', 2800, '', 'Mann C25003, Mahle LX1033'),
                        ('Масло', 'LR001995', 'Двигатель', 6500, '', 'Mobil 1 0W-40, Castrol Edge 5W-40'),
                        ('Топливный фильтр', 'LR010245', 'Двигатель', 3800, '', 'Mann WK6002, Bosch 0450905179'),
                        ('Ремень ГРМ', 'LR012345', 'Двигатель', 13000, '', 'Contitech CT1137, Gates 5670XS'),
                        ('Свечи зажигания', 'LR001234', 'Двигатель', 2000, '', 'NGK 97226, Bosch 0242235664'),
                        ('Тормозная жидкость', 'LR005678', 'Тормозная система', 1300, '', 'DOT 4, Castrol React DOT4'),
                        ('Тормозные колодки', 'LR007890', 'Тормозная система', 16000, '', 'Brembo P85012, ATE 13.0460-7307.2'),
                        ('Аккумулятор', 'LR009876', 'Электрооборудование', 19000, '', 'Varta Blue Dynamic D59, Bosch S5A08'),
                        ('Антифриз', 'LR002345', 'Охлаждение', 2200, '', 'CoolStream Premium, Sintec Luxe G12'),
                        ('Амортизаторы', 'LR003456', 'Подвеска', 27000, '', 'Bilstein 24-186643, Monroe 37167'),
                        ('Датчик кислорода', 'LR004567', 'Двигатель', 5500, '', 'Bosch 0258006537, NGK NTK 25077'),
                        ('Датчик температуры', 'LR005678', 'Двигатель', 3200, '', 'Bosch 0261231028, Hella 6PT009407-341'),
                        ('Датчик ABS', 'LR006789', 'Тормозная система', 6200, '', 'Bosch 0265004720, ATE 24.2203-0106.2'),

                        -- Land Rover Evoque Parts
                        ('Воздушный фильтр', 'LR025046', 'Двигатель', 2500, '', 'Mann C25003, Mahle LX1033'),
                        ('Масло', 'LR001996', 'Двигатель', 6000, '', 'Mobil 1 5W-30, Castrol Edge 5W-30'),
                        ('Топливный фильтр', 'LR010246', 'Двигатель', 3500, '', 'Mann WK6002, Bosch 0450905179'),
                        ('Ремень ГРМ', 'LR012346', 'Двигатель', 12000, '', 'Contitech CT1137, Gates 5670XS'),
                        ('Свечи зажигания', 'LR001235', 'Двигатель', 1800, '', 'NGK 97226, Bosch 0242235664'),
                        ('Тормозная жидкость', 'LR005679', 'Тормозная система', 1200, '', 'DOT 4, Castrol React DOT4'),
                        ('Тормозные колодки', 'LR007891', 'Тормозная система', 14000, '', 'Brembo P85012, ATE 13.0460-7307.2'),
                        ('Аккумулятор', 'LR009877', 'Электрооборудование', 17000, '', 'Varta Blue Dynamic D52, Bosch S5A05'),
                        ('Антифриз', 'LR002346', 'Охлаждение', 2000, '', 'CoolStream Premium, Sintec Luxe G12'),
                        ('Амортизаторы', 'LR003457', 'Подвеска', 25000, '', 'Bilstein 24-186643, Monroe 37167'),
                        ('Датчик кислорода', 'LR004568', 'Двигатель', 5200, '', 'Bosch 0258006537, NGK NTK 25077'),
                        ('Датчик температуры', 'LR005679', 'Двигатель', 3000, '', 'Bosch 0261231028, Hella 6PT009407-341'),
                        ('Датчик ABS', 'LR006790', 'Тормозная система', 6000, '', 'Bosch 0265004720, ATE 24.2203-0106.2');";

                    new SQLiteCommand(insertParts, connection).ExecuteNonQuery();

                    // Добавляем связи "автомобиль-запчасть"
                    string insertCarParts = @"
                        -- Mercedes G63 Parts
                        INSERT INTO CarParts (CarId, PartId) VALUES (1, 1), (1, 2), (1, 3), (1, 4), (1, 5), (1, 6), (1, 7), (1, 8), (1, 9), (1, 10), (1, 11), (1, 12), (1, 13);

                        -- Mercedes CLA 250 Parts
                        INSERT INTO CarParts (CarId, PartId) VALUES (2, 14), (2, 15), (2, 16), (2, 17), (2, 18), (2, 19), (2, 20), (2, 21), (2, 22), (2, 23), (2, 24), (2, 25), (2, 26);

                        -- BMW X5 Parts
                        INSERT INTO CarParts (CarId, PartId) VALUES (3, 27), (3, 28), (3, 29), (3, 30), (3, 31), (3, 32), (3, 33), (3, 34), (3, 35), (3, 36), (3, 37), (3, 38), (3, 39);

                        -- BMW 3 Series Parts
                        INSERT INTO CarParts (CarId, PartId) VALUES (4, 40), (4, 41), (4, 42), (4, 43), (4, 44), (4, 45), (4, 46), (4, 47), (4, 48), (4, 49), (4, 50), (4, 51), (4, 52);

                        -- Land Rover Range Rover Sport Parts
                        INSERT INTO CarParts (CarId, PartId) VALUES (5, 53), (5, 54), (5, 55), (5, 56), (5, 57), (5, 58), (5, 59), (5, 60), (5, 61), (5, 62), (5, 63), (5, 64), (5, 65);

                        -- Land Rover Evoque Parts
                        INSERT INTO CarParts (CarId, PartId) VALUES (6, 66), (6, 67), (6, 68), (6, 69), (6, 70), (6, 71), (6, 72), (6, 73), (6, 74), (6, 75), (6, 76), (6, 77), (6, 78);";

                    new SQLiteCommand(insertCarParts, connection).ExecuteNonQuery();
                }
            }
        }
    }
}
