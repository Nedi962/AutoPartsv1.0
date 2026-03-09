using AutoParts.Data;
using AutoParts.Models;
using AutoParts.Views;
using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace AutoParts.ViewModels
{
    public class PartsViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;
        private Car _car;
        private ObservableCollection<Part> _parts;

        // Конструктор без параметров для дизайнера
        public PartsViewModel()
        {
            // Не используем FullName в set - создаем новый объект
            _car = new Car
            {
                Brand = "Mercedes",
                Model = "G63",
                BodyType = "SUV",
                Generation = "2018-2023"
                // FullName не задаем - он вычисляется автоматически
            };

            _parts = new ObservableCollection<Part>();
            CopyPartInfoCommand = new RelayCommand<Part>(CopyPartInfo);
        }

        // Основной конструктор
        public PartsViewModel(Car car)
        {
            _car = car ?? throw new ArgumentNullException(nameof(car));
            _databaseService = new DatabaseService();
            LoadParts();
            CopyPartInfoCommand = new RelayCommand<Part>(CopyPartInfo);
        }

        public Car Car
        {
            get => _car;
            set
            {
                _car = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Part> Parts
        {
            get => _parts;
            set
            {
                _parts = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand<Part> CopyPartInfoCommand { get; }

        private void LoadParts()
        {
            try
            {
                var parts = _databaseService.GetPartsByCarId(Car.Id);
                Parts = new ObservableCollection<Part>(parts);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки запчастей: {ex.Message}");
            }
        }

        private void CopyPartInfo(Part part)
        {
            if (part != null)
            {
                string info = $"{part.Name}\nАртикул: {part.Article}\nКатегория: {part.Category}\nЦена: {part.Price} руб.\nАналоги: {part.Analogs}";
                Clipboard.SetText(info);
                MessageBox.Show("Информация скопирована в буфер обмена!", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}