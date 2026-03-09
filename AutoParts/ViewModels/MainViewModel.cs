using AutoParts.Data;
using AutoParts.Models;
using AutoParts.Views;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace AutoParts.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly DatabaseService _databaseService;
        private ObservableCollection<Car> _allCars;
        private ObservableCollection<Car> _filteredCars;
        private Car _selectedCar;
        private string _searchText;
        private string _selectedBrand;
        private string _selectedBodyType;

        public MainViewModel()
        {
            try
            {
                // MessageBox.Show("MainViewModel constructor started"); // можно закомментировать
                _databaseService = new DatabaseService();
                LoadCars();
                // MessageBox.Show($"MainViewModel constructor finished. Cars loaded: {AllCars?.Count ?? 0}"); // можно закомментировать
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка в конструкторе MainViewModel: {ex.Message}");
            }

            // Команды
            ShowPartsCommand = new RelayCommand<object>(ShowParts, CanShowParts);
            FilterCommand = new RelayCommand<object>(FilterCars);
        }

        public ObservableCollection<Car> AllCars
        {
            get => _allCars;
            set
            {
                _allCars = value;
                OnPropertyChanged();
                MessageBox.Show($"AllCars updated, count: {value?.Count ?? 0}");
            }
        }

        public ObservableCollection<Car> FilteredCars
        {
            get => _filteredCars;
            set
            {
                _filteredCars = value;
                OnPropertyChanged();
                MessageBox.Show($"FilteredCars updated, count: {value?.Count ?? 0}");
            }
        }

        public Car SelectedCar
        {
            get => _selectedCar;
            set
            {
                _selectedCar = value;
                OnPropertyChanged();
                (ShowPartsCommand as RelayCommand<object>)?.RaiseCanExecuteChanged();
                if (value != null)
                    MessageBox.Show($"Selected car: {value.FullName}");
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterCars(null);
            }
        }

        public string SelectedBrand
        {
            get => _selectedBrand;
            set
            {
                _selectedBrand = value;
                OnPropertyChanged();
                FilterCars(null);
            }
        }

        public string SelectedBodyType
        {
            get => _selectedBodyType;
            set
            {
                _selectedBodyType = value;
                OnPropertyChanged();
                FilterCars(null);
            }
        }

        public ICommand ShowPartsCommand { get; }
        public ICommand FilterCommand { get; }

        private void LoadCars()
        {
            try
            {
                MessageBox.Show("Loading cars...");
                var cars = _databaseService.GetAllCars();
                MessageBox.Show($"Loaded {cars.Count} cars from database");

                AllCars = new ObservableCollection<Car>(cars);
                FilteredCars = new ObservableCollection<Car>(cars);

                MessageBox.Show($"AllCars set with {AllCars.Count} cars, FilteredCars set with {FilteredCars.Count} cars");

                if (cars.Count == 0)
                {
                    MessageBox.Show("Автомобили не загружены. Проверьте базу данных.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void FilterCars(object parameter)
        {
            if (AllCars == null || AllCars.Count == 0)
            {
                System.Windows.MessageBox.Show("FilterCars: AllCars is null or empty");
                return;
            }

            System.Windows.MessageBox.Show($"FilterCars started. Total cars: {AllCars.Count}");
            System.Windows.MessageBox.Show($"SelectedBrand: '{SelectedBrand}', SelectedBodyType: '{SelectedBodyType}'");

            var query = AllCars.AsEnumerable();

            // Фильтр по тексту поиска
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(c => c.FullName.ToLower().Contains(SearchText.ToLower()));
                System.Windows.MessageBox.Show($"After text filter: {query.Count()} cars");
            }

            // Фильтр по бренду - теперь SelectedBrand это строка!
            if (!string.IsNullOrWhiteSpace(SelectedBrand) && SelectedBrand != "Все бренды")
            {
                query = query.Where(c => c.Brand == SelectedBrand);
                System.Windows.MessageBox.Show($"After brand filter ({SelectedBrand}): {query.Count()} cars");
            }

            // Фильтр по типу кузова - теперь SelectedBodyType это строка!
            if (!string.IsNullOrWhiteSpace(SelectedBodyType) && SelectedBodyType != "Все типы")
            {
                query = query.Where(c => c.BodyType == SelectedBodyType);
                System.Windows.MessageBox.Show($"After body filter ({SelectedBodyType}): {query.Count()} cars");
            }

            var filteredList = query.ToList();
            System.Windows.MessageBox.Show($"Filtered cars count: {filteredList.Count}");

            FilteredCars = new ObservableCollection<Car>(filteredList);
        }

        private bool CanShowParts(object parameter)
        {
            return SelectedCar != null;
        }

        private void ShowParts(object parameter)
        {
            if (SelectedCar != null)
            {
                MessageBox.Show($"Showing parts for: {SelectedCar.FullName}");
                var partsWindow = new PartsWindow(SelectedCar);
                partsWindow.ShowDialog();
            }
        }
    }
}