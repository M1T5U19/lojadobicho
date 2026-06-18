using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jogodobicho.Models
{
    public class Seller : User
    {
        public Seller(int id, string name, string email, string password, string phoneNumber, string document, int[] shoppingCart) : base(id, name, email, password, phoneNumber, document)
        {
            
        }
        public void sell() 
        {
            
        }

    }

}
