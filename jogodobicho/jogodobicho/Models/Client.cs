using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jogodobicho.Models
{
    public class Client : User
    {
        private int[] shoppingCart = new int[5];
        public Client(int id, string name, string email, string password, string phoneNumber, string document, int[] shoppingCart) : base(id, name, email, password, phoneNumber, document)
            {
              setShoppingCart(shoppingCart);
            }
        
        public int[] getShoppingCart() { return shoppingCart; }
        public void setShoppingCart(int[] shoppingCart) { this.shoppingCart = shoppingCart;}
        
        public void buyItem() { }

    }
    
}
