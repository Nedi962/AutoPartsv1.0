using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using System.Linq;
using AutoParts.Data;
using AutoParts.Models;

namespace AutoParts.Views
{
    public partial class PartsCatalogWindow : Window
    {
        private List<PartWithCar> allParts;
        private List<PartWithCar> filteredParts;

        public PartsCatalogWindow()
        {
            InitializeComponent();
            Loaded += PartsCatalogWindow_Loaded;
        }

        private void PartsCatalogWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadParts();
        }

        private void LoadParts()
        {
            allParts = DatabaseManager.GetAllPartsWithCars();
            filteredParts = new List<PartWithCar>(allParts);
            PartsListBox.ItemsSource = filteredParts;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void BrandFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";

            if (BrandFilter.Items[0] is ComboBoxItem brandItem)
                BrandFilter.SelectedItem = brandItem;

            if (CategoryFilter.Items[0] is ComboBoxItem categoryItem)
                CategoryFilter.SelectedItem = categoryItem;

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (allParts == null) return;

            var query = allParts.AsEnumerable();

            // Фильтр по поисковому запросу
            string searchText = SearchBox.Text?.ToLower() ?? "";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(p =>
                    p.Name.ToLower().Contains(searchText) ||
                    p.Article.ToLower().Contains(searchText) ||
                    p.CarBrand.ToLower().Contains(searchText) ||
                    p.CarModel.ToLower().Contains(searchText));
            }

            // Фильтр по марке
            if (BrandFilter.SelectedItem is ComboBoxItem brandItem &&
                brandItem.Content.ToString() != "Все марки")
            {
                string selectedBrand = brandItem.Content.ToString();
                query = query.Where(p => p.CarBrand == selectedBrand);
            }

            // Фильтр по категории
            if (CategoryFilter.SelectedItem is ComboBoxItem categoryItem &&
                categoryItem.Content.ToString() != "Все категории")
            {
                string selectedCategory = categoryItem.Content.ToString();
                query = query.Where(p => p.Category == selectedCategory);
            }

            filteredParts = query.ToList();
            PartsListBox.ItemsSource = filteredParts;
        }
    }
}