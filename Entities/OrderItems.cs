namespace AzureShop.Entities
{
    using System;
    using System.Collections.Generic;

    public partial class OrderItems
    {
        public int OrderItemID { get; set; }
        public Nullable<int> OrderID { get; set; }
        public Nullable<int> StockID { get; set; }
        public decimal Size { get; set; }
        public int Count { get; set; }

        public virtual Orders Orders { get; set; }
        public virtual ProductStock ProductStock { get; set; }


    }
}
