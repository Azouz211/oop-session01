using OOP01.Structs;
using OOP01.Structs.Classes;

namespace OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            #region A

            //DeliveryAddress address = new DeliveryAddress();
            //address.City = "Cairo";
            //address.Street = "9";

            //DeliveryAddress address1 = new DeliveryAddress();
            //address1= address;
            //address1.City = "Alex";
            //address1.Street = "10";
            //Console.WriteLine(address.Street);  
            //Console.WriteLine(address.City);

            // address is not affected by the changes made to address1 because DeliveryAddress is a struct, and structs are value types.
            // When you assign address to address1 a copy of the data is made. Therefore, modifying address1 does not affect the original address.

            #endregion
            #region B

            Customer C1 = new Customer();
            C1.Name = "Ahmed";
            Customer C2 = new Customer();
            C2 = C1;
            C2.Name = "Ali";
            Console.WriteLine(C1.Name);
            Console.WriteLine(C2.Name);
            // C1 is affected by the changes made to C2 because Customer is a class, and classes are reference types.
            #endregion





            #endregion
        }
    }
}
