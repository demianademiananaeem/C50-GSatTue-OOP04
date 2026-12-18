using AssignmentOop4;
using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOop3
{
    internal class InternationalShipment : Shipment ,ITrackable , IInsurable
    {
        private string destinationCountry;
        private decimal customsFee;
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set { destinationCountry = !string.IsNullOrWhiteSpace(value) ? value : "Cairo"; }
        }
        public decimal CustomsFee
        {
            get { return customsFee; }
            set { customsFee = value <= 0 ? 0 : value; }
        }
        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5) + CustomsFee; } }

        public InternationalShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, string city, string street, int buildingNumber, string destinationCountry, decimal customsFee) :
            base(trackingCode, description, weight, deliveryFee, city,street,buildingNumber)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"------International Shipment---------");
            Console.WriteLine($"TrackingCode: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"DeliveryFee: {DeliveryFee}");
            Console.WriteLine($"Address: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Destination Country: {destinationCountry}");
            Console.WriteLine($"CustomsFee: {CustomsFee}");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }
}
