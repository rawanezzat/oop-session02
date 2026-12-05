using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02
{
    internal class ExpressShipment: Shipment
    {
        private decimal extraFee;
        public ExpressShipment(string trackingcode, string description, double weight, decimal deliveryfee, DeliveryAddress deliveryaddress, decimal extraFee) : base(trackingcode, description, weight, deliveryfee, deliveryaddress)
        {
            ExtraFee = extraFee;
        }

        public decimal ExtraFee
        { get => extraFee;
            set
            {
             if(value>=0)
             {
                extraFee = value;
             }
                else
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Extra fee must be greater than or equal to zero.");
                }
            }
        }

        //override
        public override decimal EstimatedCost
        {
        
           get => base.EstimatedCost + ExtraFee;
        }







    }
}
