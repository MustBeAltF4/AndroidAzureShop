using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AzureShop.Entities;

namespace AzureShop.Pages
{
    public partial class CreateOrderPage : Page
    {

        private Products _selectedProduct;
        public ObservableCollection<OrderItems> Cart { get; set; }

        public CreateOrderPage(Products product)
        {
            InitializeComponent();
            this.DataContext = this;

            _selectedProduct = product;
            Cart = new ObservableCollection<OrderItems>();
            LViewCart.ItemsSource = Cart;
            LoadAvailableSizes();
        }

        private void LoadAvailableSizes()
        {
            var availableStock = _selectedProduct.ProductStock
                .Where(s => s.Quantity > 0 && s.Price.HasValue)
                .ToList();

            CBoxSize.ItemsSource = availableStock;
            if (availableStock.Any())
                CBoxSize.SelectedIndex = 0;
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (CBoxSize.SelectedItem is ProductStock selectedStock)
            {
                if (int.TryParse(TBoxCount.Text, out int count) && count > 0 && count <= selectedStock.Quantity)
                {
                    var existing = Cart.FirstOrDefault(i => i.StockID == selectedStock.StockID);
                    if (existing != null)
                    {
                        if (count > selectedStock.Quantity - existing.Count)
                        {
                            MessageBox.Show("С учётом корзины превышен остаток товара.");
                            return;
                        }
                        existing.Count += count;
                        LViewCart.Items.Refresh();
                    }
                    else
                    {
                        Cart.Add(new OrderItems {
                            StockID = selectedStock.StockID, Size = selectedStock.Size,
                            Count = count, ProductStock = selectedStock
                        });
                    }
                }
                else
                {
                    MessageBox.Show("Укажите корректное количество (не больше доступного на складе).",
                        "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void SaveOrder_Click(object sender, RoutedEventArgs e)
        {
            if (Cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                OrderService.Save(null, DateTime.Today, Cart);
                MessageBox.Show("Заказ успешно создан!", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении заказа:\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
