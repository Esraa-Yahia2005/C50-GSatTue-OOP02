using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment2_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Part 01
            #region Question1
            //Answer the following question
            //a) What is the difference between a class and a struct? 
            //Class: A reference type and it  stores a reference to the object in memory
            //When we assign it to another variable, both variables refer to the same object.
            //Struct: A value type and it stores the actual value
            //When we assign it to another variable, a copy of the value is created.

            //b) Why are classes more suitable than structs for large applications?
            //Classes are more suitable for large applications because they support inheritance,
            //polymorphism, and reference sharing.They also make it easier to 
            //organize and manage complex objects and relationships between them.

            #endregion


            #region Question2
            // a) Which class is the parent class? shipment class 


            //b) Which class is the child class? ExpressShipment class 

            //c) What members are inherited by ExpressShipment? Trackingcode

            //d) Why is inheritance better than duplicating the same code in multiple classes? 
            //Because it promotes code reusability, reduces redundancy,
            //and makes the code easier to maintain and update  and achive dry principle (Don't Repeat Yourself) 

            #endregion


            #region Question1




            #endregion


        }
    }
}
