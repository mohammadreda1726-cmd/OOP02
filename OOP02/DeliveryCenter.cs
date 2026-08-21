using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02
{
    public class DeliveryCenter
    {
        public string CenterName
        {
            get;
            set;
        }

        private Shipment[] shipments = new Shipment[20];
        public Shipment this[int index]
        {
            get
            {
                if( index >= 0 && index< shipments.Length)
                {
                    return shipments[index];
                }
                return null;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }
        public Shipment this [string trackingCode]
        {
            get
            {
                for(int i =0; i < shipments.Length; i++)
                {
                    if (shipments[i]!=null && shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }
                return null;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0;i< shipments.Length;i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }   
            }
            return false;
        }
        public void PrintAllShipments()
        {
            Console.WriteLine($"Center Name: {CenterName}");
            Console.WriteLine("=== All Shipments ===");

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    Console.WriteLine();

                    shipments[i].PrintShipment();

                    Console.WriteLine("-------------------------");
                }
            }
        }
    }
}
