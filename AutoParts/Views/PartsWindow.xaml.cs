using AutoParts.Data;
using AutoParts.Models;
using System.Windows;
using System.Windows.Controls;

namespace AutoParts.Views
{
    public partial class PartsWindow : Window
    {
        public Car Car { get; set; }

        public PartsWindow(Car car)
        {
            InitializeComponent();
            Car = car;
            DataContext = this;
            Loaded += PartsWindow_Loaded;
        }

        private void PartsWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadParts();
        }

        private void LoadParts()
        {
            PartsListBox.ItemsSource = DatabaseManager.GetPartsByCarId(Car.Id);
        }

        private void CopyPartInfo_Click(object sender, RoutedEventArgs e)
        {
            if (PartsListBox.SelectedItem is Part selectedPart)
            {
                string info = $"{selectedPart.Name}\nАртикул: {selectedPart.Article}\nКатегория: {selectedPart.Category}\nЦена: {selectedPart.Price} руб.\nАналоги: {selectedPart.Analogs}";
                Clipboard.SetText(info);
                MessageBox.Show("Информация скопирована в буфер обмена!");
            }
        }
    }
}
