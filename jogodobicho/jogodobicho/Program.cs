using jogodobicho.Models;
using System;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using System.Xml.Serialization;

User Makauli = new User(1, "Makauli", "makaulindo@gmail.com", "********", "9428345832", "documento");

Console.WriteLine(Makauli.getName());
Console.WriteLine(Makauli.getEmail());
Console.WriteLine(Makauli.getPassword());
Console.WriteLine(Makauli.getPhoneNumber());
Console.WriteLine(Makauli.getDocument());