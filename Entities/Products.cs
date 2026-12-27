namespace AzureShop.Entities
{
    using System;
    using System.Collections.Generic;

    public partial class Products
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Products()
        {
            this.ProductStock = new HashSet<ProductStock>();
        }

        public int ProductID { get; set; }
        public Nullable<int> ManufacturerID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public string Composition { get; set; }
        public Nullable<int> SubcategoryID { get; set; }

        public virtual Manufacturers Manufacturers { get; set; }
        public virtual Subcategory Subcategory { get; set; }
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ProductStock> ProductStock { get; set; }
    }
}
