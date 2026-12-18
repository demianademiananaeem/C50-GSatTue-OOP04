using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOop4
{
    internal class DeliveryReport
    {
       public void PrintShipment(ITrackable shipment)
        {
            if (shipment != null)
                Console.WriteLine(shipment.GetTrackingStatus());
            else Console.WriteLine("shipment is null.");
        }
      public void PrintInsurance(IInsurable shipment)
        {
            if (shipment != null)
                Console.WriteLine(shipment.CalculateInsurance());
            else Console.WriteLine("shipment is null.");
        }
    }
}
