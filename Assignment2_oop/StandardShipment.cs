using Assignment1_oop_Roote;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2_oop
{
    internal class StandardShipment : Shipment
    {

        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination): base(trackingCode, weight)
        {
            Description = description;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }


    }
}
