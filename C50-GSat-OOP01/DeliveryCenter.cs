using System;

namespace C50_GSat_OOP01
{
    public struct DeliveryCenter
    {
        private Shipment[] _shipments;

        public DeliveryCenter()
        {
            _shipments = new Shipment[10];
        }

        // Integer indexer
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                    return default;
                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        // String indexer
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i].TrackingCode == trackingCode)
                        return _shipments[i];
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                // empty slot = default Shipment (TrackingCode is null)
                if (_shipments[i].TrackingCode == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }
    }
}