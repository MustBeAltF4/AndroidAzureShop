using System;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AzureShop.Entities;

namespace AzureShop.Pages
{
    public partial class EditPageOrder : Page
    {
        private Orders _currentOrder;
        private ObservableCollection<OrderItems> _items;

        public EditPageOrder(Orders order)
        {
            InitializeComponent();
            _currentOrder = order;
            DPOrderDate.SelectedDate = order.DataOrder;
            _items = new ObservableCollection<OrderItems>(order.OrderItems.Select(i =>
                new OrderItems {
                    OrderItemID = i.OrderItemID, StockID = i.StockID, Count = i.Count,
                    Size = i.Size, ProductStock = i.ProductStock
                }));
            ViewItems.ItemsSource = _items;
            CboProduct.ItemsSource = App.Context.Products.AsNoTracking()
                .Include(p => p.Manufacturers).Include(p => p.ProductStock)
                .Where(p => p.ProductStock.Any(s => s.Quantity > 0 && s.Price.HasValue))
                .ToList().Select(p => new
                {
                    Display = p.Manufacturers?.Name + " | " + p.Name,
                    Sizes = p.ProductStock.Where(s => s.Quantity > 0 && s.Price.HasValue).ToList()
                }).ToList();
        }

        private void CBoxProduct_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            dynamic selected = CboProduct.SelectedItem;
            if (selected == null) return;

            CboSize.ItemsSource = selected.Sizes;
            if (CboSize.Items.Count > 0) CboSize.SelectedIndex = 0;
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            var selectedStock = CboSize.SelectedItem as ProductStock;

            if (selectedStock == null)
            {
                MessageBox.Show("Выберите товар и объём.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TbCount.Text, out int count) || count <= 0)
            {
                MessageBox.Show("Укажите корректное количество.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var existing = _items.FirstOrDefault(i => i.StockID == selectedStock.StockID);
            if (existing != null)
            {
                if (existing.Count > int.MaxValue - count)
                {
                    MessageBox.Show("Слишком большое количество.");
                    return;
                }
                existing.CountText = (existing.Count + count).ToString();
                ViewItems.Items.Refresh();
            }
            else
            {
                var newItem = new OrderItems
                {
                    OrderID = _currentOrder.OrderID,
                    StockID = selectedStock.StockID,
                    Size = selectedStock.Size,
                    Count = count,
                    ProductStock = selectedStock
                };
                _items.Add(newItem);

            }

            TbCount.Text = "1";
        }

        private void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as Button)?.DataContext as OrderItems;
            if (item == null) return;

            if (MessageBox.Show($"Удалить «{item.ProductStock?.Products?.Name}» из заказа?",
                "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.No)
                return;

            _items.Remove(item);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!DPOrderDate.SelectedDate.HasValue || _items.Any(i => i.Count <= 0))
                    throw new InvalidOperationException("Укажите дату и положительное количество.");
                OrderService.Save(_currentOrder, DPOrderDate.SelectedDate.Value, _items);
                MessageBox.Show("Заказ успешно сохранён!", "Готово",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении:\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GoBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
