using Assignment1_oop_Roote;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2_oop
{
    public class Shipment
    {
        public string TrackingCode
        {
            get; set;
        }
        public string Description
        {
            get; set;
        }
        public decimal Weight
        {
            get; set;
        }
        public decimal DeliveryFee { get; set; }
        public DeliveryAddress Destination { get; set; }

        public Shipment()
        {
        }
        public Shipment(string trackingCode)
        {
            this.TrackingCode = trackingCode;
        }

        public Shipment(string trackingCode, decimal weight)
        {
            this.TrackingCode = trackingCode;
            this.Weight = weight;

        }

        public decimal EstimatedCost
        {
            get { return Weight * 10; }
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
    }
}
