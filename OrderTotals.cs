using System;
using System.Linq;
using System.ComponentModel;

namespace AzureShop.Entities
{
    // Отдельно от файлов, которые перезаписывает Model1.tt.
    public partial class OrderItems : INotifyPropertyChanged
    {
        private string _countText;
        public event PropertyChangedEventHandler PropertyChanged;

        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public string CountText
        {
            get { return _countText ?? Count.ToString(); }
            set
            {
                _countText = value;
                Count = int.TryParse(value, out int count) && count > 0 ? count : 0;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CountText)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FinalPrice)));
            }
        }

        public decimal FinalPrice => Math.Round((ProductStock?.Price ?? 0m) * 0.95m * Count,
            2, MidpointRounding.AwayFromZero);
    }

    public partial class Orders
    {
        public decimal SumOrder => OrderItems.Sum(i => i.FinalPrice);
    }
}
