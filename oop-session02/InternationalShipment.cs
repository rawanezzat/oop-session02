using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02
{
    internal class InternationalShipment :Shipment
    {
        private string destinationCountry;

        private decimal customsFee;

        public InternationalShipment(string trackingcode, string description, double weight, decimal deliveryfee, DeliveryAddress deliveryaddress, string destinationCountry, decimal customsFee) : base(trackingcode, description, weight, deliveryfee, deliveryaddress)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public string DestinationCountry {
            get => destinationCountry;
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Destination country cannot be null or whitespace.");
                }
                destinationCountry = value;
            }
        }
        public decimal CustomsFee 
        { 
            get => customsFee;
            set
            {
                if(value<0)
                {
                    throw new ArgumentException("Customs fee cannot be negative.");
                }
                customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {

            get => base.EstimatedCost + CustomsFee;
        }
    }
}
