using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jogodobicho.Models
{
    public class Products
    {
        private int Id;
        private string Category;
        private string Name;
        private string Description;
        private double Price;
        private int Sales;
        private int Stock;

        public Products(int Id, string Category, string Name, string Description, double Price, int Sales, int Stock)
        {
            setId(Id);
            setCategory(Category);
            setName(Name);
            setDescription(Description);
            setPrice(Price);
            setSales(Sales);
            setStock(Stock);
        }
        public int getId()
        {
            return Id;
        }

        public void setId(int Id)
        {
            this.Id = Id;
        }

        public void setCategory(string category)
        {
            this.Category = category;
        }
        public string getName()
        {
            return Name;
        }
        public void setName(string name)
        {
            this.Name = name;
        }
        public string getDescription()
        {
            return Description;
        }
        public void setDescription(string description)
        {
            this.Description = description;
        }
        public double getPrice()
        {
            return Price;
        }
        public void setPrice(double price)
        {
            this.Price = price;
        }
        public int getSales() 
        {
            return Sales;
        }
        public void setSales(int Sales) 
        {
            this.Sales = Sales;
        }
        public int setStock()
        {
            return Stock;
        }
        public void setStock(int Stock)
        {
            this.Stock = Stock;
        }

    }
}
