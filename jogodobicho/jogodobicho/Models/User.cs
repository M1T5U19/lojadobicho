using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jogodobicho.Models
{
    public class User
    {
        public int id;
        private string name ;
        private string email;
        private string password;
        private string phoneNumber;
        private string document;

        public User(int id, string name, string email, string password, string phoneNumber, string document)
        {
            this.id = id;
            this.name = name;
            this.email = email;
            this.password = password;
            this.phoneNumber = phoneNumber;
            this.document = document;
        }

        public int getId() { return id; }
        public void setId(int id) { this.id = id; }
        public string getName() { return name; }
        public void setName(string name) { this.name = name; }
        public string getEmail() { return email; }
        public void setEmail(string email) { this.email = email; } 
        public string getPassword() { return password; }
        public void setPassword(string password) {  this.password = password; }
        public string getPhoneNumber() { return phoneNumber; }
        public void setPhoneNumber(string phoneNumber) { this.phoneNumber = phoneNumber; }
        public string getDocument() { return document; }
        public void setDocument(string document) { this.document = document; }

    }
}
