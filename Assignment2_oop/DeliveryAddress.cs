using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2_oop
{
   
        public struct DeliveryAddress
        {
            private string city;
            private string street;
            private int buildingNumber;

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                this.city = city;
                this.street = street;
                this.buildingNumber = buildingNumber;
            }

            public string City
            {
                get { return city; }
                set { city = value; }
            }

            public string Street
            {
                get { return street; }
                set { street = value; }
            }

            public int BuildingNumber
            {
                get { return buildingNumber; }
                set { buildingNumber = value; }
            }

            public string GetFullAddress()
            {
                return $"{City}, {Street}, Building Number: {BuildingNumber}";
            }
        }
       
    }



