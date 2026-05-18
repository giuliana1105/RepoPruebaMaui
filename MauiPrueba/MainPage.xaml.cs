using MauiPrueba.Models;
using MauiPrueba.Services;

namespace MauiPrueba
{
    public partial class MainPage : ContentPage
    {
        private readonly DatabaseService _databaseService;
        private Vehiculo _selectedItem;

        public MainPage(DatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadItemsAsync();
        }

        private async Task LoadItemsAsync()
        {
            var items = await _databaseService.GetItemsAsync();
            ItemsCollectionView.ItemsSource = items;
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MarcaEntry.Text))
            {
                await DisplayAlert("Error", "Por favor ingrese una marca", "OK");
                return;
            }

            if (_selectedItem == null)
            {
                _selectedItem = new Vehiculo();
            }

            _selectedItem.Marca = MarcaEntry.Text;
            _selectedItem.Modelo = ModeloEntry.Text;
            _selectedItem.Placa = PlacaEntry.Text;

            await _databaseService.SaveItemAsync(_selectedItem);
            
            ClearForm();
            await LoadItemsAsync();
        }

        private void OnClearClicked(object sender, EventArgs e)
        {
            ClearForm();
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var item = button?.CommandParameter as Vehiculo;

            if (item != null)
            {
                bool confirm = await DisplayAlert("Confirmar", $"¿Desea eliminar el vehículo '{item.Marca} {item.Modelo}'?", "Sí", "No");
                if (confirm)
                {
                    await _databaseService.DeleteItemAsync(item);
                    ClearForm();
                    await LoadItemsAsync();
                }
            }
        }

        private void OnItemSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Vehiculo item)
            {
                _selectedItem = item;
                MarcaEntry.Text = item.Marca;
                ModeloEntry.Text = item.Modelo;
                PlacaEntry.Text = item.Placa;
            }
        }

        private void ClearForm()
        {
            _selectedItem = null;
            MarcaEntry.Text = string.Empty;
            ModeloEntry.Text = string.Empty;
            PlacaEntry.Text = string.Empty;
            ItemsCollectionView.SelectedItem = null;
        }
    }
}
