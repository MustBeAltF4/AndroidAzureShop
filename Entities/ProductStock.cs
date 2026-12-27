namespace AzureShop.Entities
{
    using System;
    using System.Collections.Generic;

    public partial class ProductStock
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public ProductStock()
        {
            this.OrderItems = new HashSet<OrderItems>();
        }

        public int StockID { get; set; }
        public Nullable<int> ProductID { get; set; }
        public decimal Size { get; set; }          // Объём накопителя в ГБ
        public int Quantity { get; set; }
        public Nullable<decimal> Price { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderItems> OrderItems { get; set; }
        public virtual Products Products { get; set; }
    }
}
