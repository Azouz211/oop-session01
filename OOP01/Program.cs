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

            //Customer C1 = new Customer();
            //C1.Name = "Ahmed";
            //Customer C2 = new Customer();
            //C2 = C1;
            //C2.Name = "Ali";
            //Console.WriteLine(C1.Name);
            //Console.WriteLine(C2.Name);
            // C1 is affected by the changes made to C2 because Customer is a class, and classes are reference types.
            #endregion

            #endregion

            #region Question 2

            #region a 

            // 1- No Validation can cause invalid data like nigative weight or empty description.
            // 2- any code can modify the fields directly without any control or validation.
            // 3- No encapsulation, which can lead to maintenance issues and bugs in the code.
            // 4- No methods to perform operations on the data, which can lead to code duplication and inconsistencies.

            #endregion

            #region b

            /*
             * 1- Use properties instead of public fields to encapsulate the data and provide validation.
             * 2- Use private fields to store the data and provide public methods to access and modify the data.
             * 3- Use constructors to initialize the data and ensure that the object is in a valid state.
             * 4- Use methods to perform operations on the data and avoid code duplication.
             * 
             */


            #endregion


            #endregion
        }
    }
}
