using AutoParts.Data;
using AutoParts.Models;
using System.Windows;

namespace AutoParts.Views
{
    public partial class CarDetailWindow : Window
    {
        public CarDetailWindow(Car car)
        {
            InitializeComponent();

            // Заголовок
            CarTitle.Text = $"{car.Brand} {car.Model}";
            CarSubtitle.Text = $"{car.BodyType} • {car.Generation}";

            // Загружаем детальную информацию
            LoadCarDetails(car.Id);
        }

        private void LoadCarDetails(int carId)
        {
            var details = DatabaseManager.GetCarDetail(carId);

            if (details != null)
            {
                // Общая информация
                CountryText.Text = details.Country;
                CarClassText.Text = details.CarClass;
                DoorsText.Text = details.Doors.ToString();
                SeatsText.Text = details.Seats.ToString();
                SteeringText.Text = details.Steering;

                // Размеры
                LengthText.Text = $"{details.Length} мм";
                WidthText.Text = $"{details.Width} мм";
                HeightText.Text = $"{details.Height} мм";
                WheelbaseText.Text = $"{details.Wheelbase} мм";
                GroundClearanceText.Text = $"{details.GroundClearance} мм";

                // Эксплуатационные показатели
                MaxSpeedText.Text = $"{details.MaxSpeed} км/ч";
                AccelerationText.Text = $"{details.Acceleration} с";
                FuelConsumptionText.Text = details.FuelConsumption;
                FuelTypeText.Text = details.FuelType;
                EcoClassText.Text = details.EcoClass;

                // Двигатель
                EngineTypeText.Text = details.EngineType;
                EnginePositionText.Text = details.EnginePosition;
                EngineVolumeText.Text = $"{details.EngineVolume} см³";
                AspirationText.Text = details.Aspiration;
                HorsePowerText.Text = $"{details.HorsePower} л.с.";
                TorqueText.Text = $"{details.Torque} Н·м";
            }
        }
    }
}