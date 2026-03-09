using AutoParts.Data;
using AutoParts.Models;
using System.Windows;

namespace AutoParts.Views
{
    public partial class PartsWindow : Window
    {
        public PartsWindow(Car car)
        {
            InitializeComponent();

            // Отображаем информацию об автомобиле
            CarNameText.Text = $"{car.Brand} {car.Model}";
            CarDetailsText.Text = $"{car.BodyType}, {car.Generation}";

            // Загружаем запчасти
            LoadParts(car.Id);
        }

        private void LoadParts(int carId)
        {
            var parts = DatabaseManager.GetPartsByCarId(carId);
            PartsItemsControl.ItemsSource = parts;
        }
    }
}