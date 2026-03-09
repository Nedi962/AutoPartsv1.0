using System;
using System.Data.SQLite;
using System.IO;
using System.Windows;

namespace AutoParts.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            string dbPath = "AutoParts.db";
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dbPath);

            // Проверяем существование файла БД
            bool dbExists = File.Exists(fullPath);

            // Для отладки покажем путь к БД
            MessageBox.Show($"Путь к БД: {fullPath}\nФайл существует: {dbExists}");

            using (var connection = new SQLiteConnection($"Data Source={dbPath};Version=3;"))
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

                // ДОБАВЛЯЕМ создание таблицы CarDetails
                string createCarDetailsTable = @"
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

                new SQLiteCommand(createCarsTable, connection).ExecuteNonQuery();
                new SQLiteCommand(createPartsTable, connection).ExecuteNonQuery();
                new SQLiteCommand(createCarPartsTable, connection).ExecuteNonQuery();
                new SQLiteCommand(createCarDetailsTable, connection).ExecuteNonQuery(); // ДОБАВЛЯЕМ

                // Проверка на наличие данных
                string checkCars = "SELECT COUNT(*) FROM Cars;";
                int carCount = Convert.ToInt32(new SQLiteCommand(checkCars, connection).ExecuteScalar());

                MessageBox.Show($"Найдено автомобилей в БД: {carCount}");

                if (carCount == 0)
                {
                    MessageBox.Show("БД пуста. Заполняем данными...");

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

                    // Добавление запчастей (основные)
                    string insertParts = @"
                        INSERT INTO Parts (Name, Article, Category, Price, ImagePath, Analogs) VALUES
                        -- Базовые запчасти (ID 1-3)
                        ('Воздушный фильтр', 'A0001700544', 'Двигатель', 2500, '', 'Mann C25003, Mahle LX1033'),
                        ('Масло моторное 5W-40', 'A0009898803', 'Двигатель', 6000, '', 'Mobil 1 0W-40, Castrol Edge 5W-40'),
                        ('Тормозные колодки', 'A0014200503', 'Тормозная система', 15000, '', 'Brembo P85012, ATE 13.0460-7307.2'),
                        
                        -- Mercedes G63 (ID 4-11)
                        ('Турбокомпрессор G63', '1570988001', 'Турбонаддув', 85000, '', 'Garrett, IHI'),
                        ('Масляный фильтр G63', 'A0001800009', 'Фильтры', 800, '', 'Mann, Mahle'),
                        ('Тормозные диски передние G63', '34116886478', 'Тормозная система', 15000, '', 'Brembo, ATE'),
                        ('Салонный фильтр G63', 'A0008304200', 'Фильтры', 1200, '', 'Mann, Mahle, Bosch'),
                        ('Свечи зажигания G63', 'A0001588203', 'Двигатель', 1800, '', 'NGK 97226, Bosch 0242235664'),
                        ('Аккумулятор G63', 'A0009822803', 'Электрооборудование', 18000, '', 'Varta Blue Dynamic D59, Bosch S5A08'),
                        ('Амортизаторы G63', 'A0049890203', 'Подвеска', 25000, '', 'Bilstein 24-186643, Monroe 37167'),
                        
                        -- Mercedes CLA 250 (ID 12-18)
                        ('Воздушный фильтр CLA', 'A0011700544', 'Двигатель', 2000, '', 'Mann C25003, Mahle LX1033'),
                        ('Масло CLA', 'A0009898804', 'Двигатель', 5000, '', 'Mobil 1 5W-30, Liqui Moly 5W-30'),
                        ('Тормозные колодки CLA', 'A0014200504', 'Тормозная система', 12000, '', 'Brembo P85012, ATE 13.0460-7307.2'),
                        ('Топливный фильтр CLA', 'A0019897604', 'Двигатель', 3000, '', 'Mann WK6002, Bosch 0450905179'),
                        ('Ремень ГРМ CLA', 'A0019896804', 'Двигатель', 10000, '', 'Contitech CT1137, Gates 5670XS'),
                        ('Свечи зажигания CLA', 'A0001588204', 'Двигатель', 1500, '', 'NGK 97226, Bosch 0242235664'),
                        ('Аккумулятор CLA', 'A0009822804', 'Электрооборудование', 15000, '', 'Varta Blue Dynamic D52, Bosch S5A05'),
                        
                        -- BMW X5 (F15) (ID 19-31)
                        ('Воздушный фильтр X5', '13717541699', 'Двигатель', 2200, '', 'Mann C25003, Mahle LX1033'),
                        ('Масло X5', '07510017125', 'Двигатель', 5500, '', 'Mobil 1 0W-40, Liqui Moly 5W-40'),
                        ('Турбина N57D30', '11628535407', 'Турбонаддув', 95000, '', 'Garrett, Bosch'),
                        ('Рычаг передний левый', '31126855881', 'Подвеска', 12500, '', 'Lemförder, TRW'),
                        ('Соленоиды АКПП', '24316868772', 'Трансмиссия', 18000, '', 'ZF, Meyle'),
                        ('Диски тормозные передние X5', '34116868939', 'Тормозная система', 17320, '', 'ATE, Textar'),
                        ('Салонный фильтр X5', '64319317285', 'Фильтры', 1200, '', 'Mann, Mahle, Bosch'),
                        ('Топливный фильтр X5', '13327541699', 'Фильтры', 3200, '', 'Mann, Bosch'),
                        ('Амортизатор передний X5', '31316772343', 'Подвеска', 22000, '', 'Bilstein, Monroe'),
                        ('Датчик кислорода X5', '11787541699', 'Двигатель', 5200, '', 'Bosch, NGK'),
                        ('Тормозная жидкость X5', '83192365941', 'Тормозная система', 1100, '', 'DOT 4, Castrol React DOT4'),
                        ('Антифриз X5', '82141467704', 'Охлаждение', 1900, '', 'CoolStream Premium, Sintec Luxe G12'),
                        
                        -- BMW 3 Series (G20) (ID 32-43)
                        ('Воздушный фильтр 3 Series', '13721741699', 'Двигатель', 1900, '', 'Mann, Mahle'),
                        ('Масло моторное 5W-30', '83212461875', 'Двигатель', 4800, '', 'Mobil 1, Liqui Moly'),
                        ('Тормозные колодки передние 3 Series', '34106880466', 'Тормозная система', 8500, '', 'Textar, TRW'),
                        ('Свечи зажигания 3 Series', '12120037486', 'Двигатель', 1400, '', 'NGK, Bosch'),
                        ('Ремень ГРМ 3 Series', '11367541699', 'Двигатель', 9500, '', 'Contitech, Gates'),
                        ('Аккумулятор 3 Series', '61219385964', 'Электрооборудование', 14000, '', 'Varta, Bosch'),
                        ('Топливный фильтр 3 Series', '13307541699', 'Двигатель', 2800, '', 'Mann WK6002, Bosch 0450905179'),
                        ('Амортизаторы 3 Series', '31306772343', 'Подвеска', 19000, '', 'Bilstein 24-186643, Monroe 37167'),
                        ('Датчик кислорода 3 Series', '11780541699', 'Двигатель', 4700, '', 'Bosch 0258006537, NGK NTK 25077'),
                        ('Датчик температуры 3 Series', '13620741699', 'Двигатель', 2400, '', 'Bosch 0261231028, Hella 6PT009407-341'),
                        ('Датчик ABS 3 Series', '34506783245', 'Тормозная система', 5200, '', 'Bosch 0265004720, ATE 24.2203-0106.2'),
                        
                        -- Land Rover Range Rover Sport (L494) (ID 44-57)
                        ('Воздушный фильтр RR Sport', 'LR025045', 'Двигатель', 2800, '', 'Mann, Mahle'),
                        ('Масло RR Sport', 'LR001995', 'Двигатель', 6500, '', 'Mobil 1 0W-40, Castrol Edge 5W-40'),
                        ('Амортизатор передний RR Sport', 'LR045996', 'Подвеска', 25000, '', 'Bilstein, Monroe'),
                        ('Колодки тормозные передние RR Sport', 'LR134777', 'Тормозная система', 8500, '', 'TRW, Textar'),
                        ('Радиатор RR Sport', 'LR104977', 'Система охлаждения', 32000, '', 'Nissens, Valeo'),
                        ('Топливный фильтр RR Sport', 'LR010245', 'Фильтры', 3800, '', 'Bosch, Mann'),
                        ('Тормозные диски передние RR Sport', 'LR092992', 'Тормозная система', 16000, '', 'Brembo, ATE'),
                        ('Рычаг передний RR Sport', 'LR034259', 'Подвеска', 18000, '', 'Lemförder, Meyle'),
                        ('Сайлентблоки RR Sport', 'LR034258', 'Подвеска', 4500, '', 'Lemförder, Febi'),
                        ('Ремень ГРМ RR Sport', 'LR012345', 'Двигатель', 13000, '', 'Contitech CT1137, Gates 5670XS'),
                        ('Свечи зажигания RR Sport', 'LR001234', 'Двигатель', 2000, '', 'NGK 97226, Bosch 0242235664'),
                        ('Аккумулятор RR Sport', 'LR009876', 'Электрооборудование', 19000, '', 'Varta Blue Dynamic D59, Bosch S5A08'),
                        ('Антифриз RR Sport', 'LR002345', 'Охлаждение', 2200, '', 'CoolStream Premium, Sintec Luxe G12'),
                        
                        -- Land Rover Evoque (L538) (ID 58-70)
                        ('Воздушный фильтр Evoque', 'LR025046', 'Двигатель', 2500, '', 'Mann, Mahle'),
                        ('Масло моторное 5W-30 Evoque', 'LR001996', 'Двигатель', 6000, '', 'Mobil 1, Castrol'),
                        ('Тормозные колодки передние Evoque', 'LR007891', 'Тормозная система', 14000, '', 'Brembo, ATE'),
                        ('Амортизатор задний Evoque', 'LR034260', 'Подвеска', 19000, '', 'Bilstein, Monroe'),
                        ('Топливный фильтр Evoque', 'LR010246', 'Фильтры', 3500, '', 'Mann, Bosch'),
                        ('Свечи зажигания Evoque', 'LR001235', 'Двигатель', 1800, '', 'NGK, Bosch'),
                        ('Аккумулятор Evoque', 'LR009877', 'Электрооборудование', 17000, '', 'Varta, Bosch'),
                        ('Ремень ГРМ Evoque', 'LR012346', 'Двигатель', 12000, '', 'Contitech CT1137, Gates 5670XS'),
                        ('Амортизатор передний Evoque', 'LR003457', 'Подвеска', 25000, '', 'Bilstein 24-186643, Monroe 37167'),
                        ('Тормозная жидкость Evoque', 'LR005679', 'Тормозная система', 1200, '', 'DOT 4, Castrol React DOT4'),
                        ('Датчик кислорода Evoque', 'LR004568', 'Двигатель', 5200, '', 'Bosch 0258006537, NGK NTK 25077'),
                        ('Датчик температуры Evoque', 'LR005679', 'Двигатель', 3000, '', 'Bosch 0261231028, Hella 6PT009407-341'),
                        ('Датчик ABS Evoque', 'LR006790', 'Тормозная система', 6000, '', 'Bosch 0265004720, ATE 24.2203-0106.2');";

                    new SQLiteCommand(insertParts, connection).ExecuteNonQuery();

                    // Добавляем связи CarParts
                    string insertCarParts = @"
                        -- Mercedes G63 (CarId=1) - PartId 1-11
                        INSERT INTO CarParts (CarId, PartId) VALUES 
                        (1, 1), (1, 2), (1, 3), (1, 4), (1, 5), (1, 6), (1, 7), (1, 8), (1, 9), (1, 10), (1, 11);

                        -- Mercedes CLA 250 (CarId=2) - PartId 1,2,3,12-18
                        INSERT INTO CarParts (CarId, PartId) VALUES 
                        (2, 1), (2, 2), (2, 3), (2, 12), (2, 13), (2, 14), (2, 15), (2, 16), (2, 17), (2, 18);

                        -- BMW X5 (CarId=3) - PartId 1,2,3,19-31
                        INSERT INTO CarParts (CarId, PartId) VALUES 
                        (3, 1), (3, 2), (3, 3), (3, 19), (3, 20), (3, 21), (3, 22), (3, 23), (3, 24), (3, 25), (3, 26), (3, 27), (3, 28), (3, 29), (3, 30), (3, 31);

                        -- BMW 3 Series (CarId=4) - PartId 1,2,3,32-43
                        INSERT INTO CarParts (CarId, PartId) VALUES 
                        (4, 1), (4, 2), (4, 3), (4, 32), (4, 33), (4, 34), (4, 35), (4, 36), (4, 37), (4, 38), (4, 39), (4, 40), (4, 41), (4, 42), (4, 43);

                        -- Land Rover Range Rover Sport (CarId=5) - PartId 1,2,3,44-57
                        INSERT INTO CarParts (CarId, PartId) VALUES 
                        (5, 1), (5, 2), (5, 3), (5, 44), (5, 45), (5, 46), (5, 47), (5, 48), (5, 49), (5, 50), (5, 51), (5, 52), (5, 53), (5, 54), (5, 55), (5, 56), (5, 57);

                        -- Land Rover Evoque (CarId=6) - PartId 1,2,3,58-70
                        INSERT INTO CarParts (CarId, PartId) VALUES 
                        (6, 1), (6, 2), (6, 3), (6, 58), (6, 59), (6, 60), (6, 61), (6, 62), (6, 63), (6, 64), (6, 65), (6, 66), (6, 67), (6, 68), (6, 69), (6, 70);";

                    new SQLiteCommand(insertCarParts, connection).ExecuteNonQuery();

                    // ДОБАВЛЯЕМ данные в CarDetails
                    string insertCarDetails = @"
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

                    new SQLiteCommand(insertCarDetails, connection).ExecuteNonQuery();

                    MessageBox.Show("Данные успешно добавлены!");
                }

                // Проверим количество запчастей
                string checkParts = "SELECT COUNT(*) FROM Parts;";
                int partCount = Convert.ToInt32(new SQLiteCommand(checkParts, connection).ExecuteScalar());
                MessageBox.Show($"Найдено запчастей в БД: {partCount}");

                // Проверим наличие данных в CarDetails
                string checkDetails = "SELECT COUNT(*) FROM CarDetails;";
                int detailsCount = Convert.ToInt32(new SQLiteCommand(checkDetails, connection).ExecuteScalar());
                MessageBox.Show($"Найдено записей в CarDetails: {detailsCount}");
            }
        }
    }
}