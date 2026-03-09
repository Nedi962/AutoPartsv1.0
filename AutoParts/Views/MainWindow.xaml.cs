using AutoParts.Data;
using AutoParts.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AutoParts.Views
{
    public partial class MainWindow : Window
    {
        private List<Car> allCars;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            DatabaseInitializer.Initialize();
            allCars = DatabaseManager.GetCars();
            CarsListBox.ItemsSource = allCars;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterCars();
        }

        private void BrandFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterCars();
        }

        private void BodyTypeFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterCars();
        }

        private void CarsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Можно добавить логику при выборе автомобиля
        }

        private void FilterCars()
        {
            if (allCars == null) return;

            IEnumerable<Car> filteredCars = allCars;

            // Фильтр по тексту поиска
            string searchText = SearchTextBox.Text;
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filteredCars = filteredCars.Where(c =>
                    c.Brand.ToLower().Contains(searchText.ToLower()) ||
                    c.Model.ToLower().Contains(searchText.ToLower()));
            }

            // Фильтр по бренду
            if (BrandFilterComboBox.SelectedItem is ComboBoxItem brandItem &&
                brandItem.Content.ToString() != "Все бренды")
            {
                filteredCars = filteredCars.Where(c =>
                    c.Brand == brandItem.Content.ToString());
            }

            // Фильтр по типу кузова
            if (BodyTypeFilterComboBox.SelectedItem is ComboBoxItem bodyItem &&
                bodyItem.Content.ToString() != "Все типы")
            {
                filteredCars = filteredCars.Where(c =>
                    c.BodyType == bodyItem.Content.ToString());
            }

            CarsListBox.ItemsSource = filteredCars.ToList();
        }

        private void ShowParts_Click(object sender, RoutedEventArgs e)
        {
            if (CarsListBox.SelectedItem is Car selectedCar)
            {
                var partsWindow = new PartsWindow(selectedCar);
                partsWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите автомобиль!", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CarDetails_Click(object sender, RoutedEventArgs e)
        {
            if (CarsListBox.SelectedItem is Car selectedCar)
            {
                var detailsWindow = new CarDetailWindow(selectedCar);
                detailsWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите автомобиль!", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void OpenPartsCatalog_Click(object sender, RoutedEventArgs e)
        {
            var catalogWindow = new PartsCatalogWindow();
            catalogWindow.ShowDialog();
        }
    }
}