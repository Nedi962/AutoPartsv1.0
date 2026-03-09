using AutoParts.Models;
using System;
using System.Collections.Generic;
using System.Windows;

namespace AutoParts.Data
{
    public class DatabaseService : IDisposable
    {
        public DatabaseService()
        {
            try
            {
                // Инициализируем БД при создании сервиса
                DatabaseInitializer.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации БД: {ex.Message}");
            }
        }

        public List<Car> GetAllCars()
        {
            try
            {
                return DatabaseManager.GetCars();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки автомобилей: {ex.Message}");
                return new List<Car>();
            }
        }

        public List<Part> GetPartsByCarId(int carId)
        {
            try
            {
                return DatabaseManager.GetPartsByCarId(carId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки запчастей: {ex.Message}");
                return new List<Part>();
            }
        }

        public void Dispose()
        {
            // Ничего не делаем
        }
    }
}