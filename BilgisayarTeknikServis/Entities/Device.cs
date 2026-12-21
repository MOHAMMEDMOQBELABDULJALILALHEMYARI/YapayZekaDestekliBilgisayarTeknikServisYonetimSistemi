using System;
using System.Collections.Generic;
using System.Text;

namespace BilgisayarTeknikServis.Entities
{
    // Musteriye ait bilgisayar veya donanim bilgilerini tutan sinif
    public class Device : BaseEntity
    {
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string DeviceType { get; set; } = "Laptop"; // Laptop, Desktop vb.

        // Hangi musteriye ait oldugunu gosteren yabanci anahtar (Foreign Key)
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        // Bir cihazin birden fazla servis kaydi olabilir
        public List<ServiceTicket> ServiceTickets { get; set; } = new();
    }
}
