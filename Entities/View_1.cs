namespace AzureShop.Entities
{
    using System;
    using System.Collections.Generic;

    public partial class View_1
    {
        public string ManufacturerName { get; set; }
        public string ProductName { get; set; }
        public string Composition { get; set; }
        public string ImagePath { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public Nullable<decimal> Price { get; set; }
        public int ProductID { get; set; }
        public Nullable<int> TotalQuantity { get; set; }
        public string AvailabilityStatus { get; set; }
        public Nullable<decimal> FinalPrice { get; set; }
        public string SizeRange { get; set; }
    }
}
