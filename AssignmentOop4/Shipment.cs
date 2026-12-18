using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOop3
{
    internal abstract class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;
        public string TrackingCode
        {
            get { return trackingCode; }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value)) description = value;
                else description = "Unknown";
            }
        }
        public decimal Weight
        {
            get { return weight; }
            set { if (value > 0) weight = value; }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set { if (value >= 0) deliveryFee = value; }
        }
        public DeliveryAddress Destination { get; set; }
        public abstract decimal EstimatedCost { get; }

        public Shipment(string trackingCode)
        {
            this.trackingCode = !string.IsNullOrWhiteSpace(trackingCode) ? trackingCode : "1A";
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Cairo", "Unknown", 0);
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber)
        {
            this.trackingCode = !string.IsNullOrWhiteSpace(trackingCode) ? trackingCode : "1A";
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = new DeliveryAddress(city, street, buildingNumber);
        }
        public bool UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
                return true;
            }
            return false;
        }
        public bool UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
                return true;
            }
            return false;
        }
        public bool UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight > 0)
            {
                Weight = newWeight + extraPackingWeight;
                return true;
            }
            return false;
        }
        public abstract void PrintShipment();
       

    }
}
