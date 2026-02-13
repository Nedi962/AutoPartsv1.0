using AutoParts.Data;
using AutoParts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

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

        private void FilterCars()
        {
            try
            {
                if (allCars == null)
                {
                    return;
                }

                IEnumerable<Car> filteredCars = allCars;

                string searchText = SearchTextBox.Text;
                if (!string.IsNullOrEmpty(searchText))
                {
                    filteredCars = filteredCars.Where(car => car.FullName.ToLower().Contains(searchText.ToLower()));
                }

                if (BrandFilterComboBox.SelectedItem != null)
                {
                    ComboBoxItem selectedBrandItem = BrandFilterComboBox.SelectedItem as ComboBoxItem;
                    if (selectedBrandItem != null && selectedBrandItem.Content.ToString() != "Все бренды")
                    {
                        filteredCars = filteredCars.Where(car => car.Brand == selectedBrandItem.Content.ToString());
                    }
                }

                if (BodyTypeFilterComboBox.SelectedItem != null)
                {
                    ComboBoxItem selectedBodyTypeItem = BodyTypeFilterComboBox.SelectedItem as ComboBoxItem;
                    if (selectedBodyTypeItem != null && selectedBodyTypeItem.Content.ToString() != "Все типы")
                    {
                        filteredCars = filteredCars.Where(car => car.BodyType == selectedBodyTypeItem.Content.ToString());
                    }
                }

                CarsListBox.ItemsSource = filteredCars.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при фильтрации: {ex.Message}");
            }
        }

        private void ShowParts_Click(object sender, RoutedEventArgs e)
        {
            if (CarsListBox.SelectedItem is Car selectedCar)
            {
                var partsWindow = new PartsWindow(selectedCar);
                partsWindow.Show();
            }
            else
            {
                MessageBox.Show("Выберите автомобиль!");
            }
        }
    }
}
