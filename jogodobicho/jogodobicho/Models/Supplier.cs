using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jogodobicho.Models
{
    public class supplier : Products
    {
        private string shopName;
        private string shopLocation;
        private Products product;

        public supplier(int Id, string shopName, string shopLocation, string Category, string Name, string Description, double Price, int Sales, int Stock) : base(Id, Category, Name, Description, Price, Sales, Stock)
        {
            setShopName(shopName);
            setShopLocation(shopLocation);
            setProduct(Id, Category, Name, Description, Price, Sales, Stock);

        }

        public void setShopName(string shopName) { this.shopName = shopName; }
        public string getShopName() { return this.shopName; }

        public void setShopLocation(string shopLocation) { this.shopLocation = shopLocation; }
        public string getShopLocation() { return this.shopLocation; }

        public void setProduct(int Id, string Category, string Name, string Description, double Price, int Sales, int Stock)
        {
            this.product = new Products(Id, Category, Name, Description, Price, Sales, Stock);
         }
    }
}
