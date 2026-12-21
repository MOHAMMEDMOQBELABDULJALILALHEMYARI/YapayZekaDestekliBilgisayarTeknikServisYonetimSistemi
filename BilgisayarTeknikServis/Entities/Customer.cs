using System;
using System.Collections.Generic;
using System.Text;

namespace BilgisayarTeknikServis.Entities
{
    // Musteri bilgilerini tutan sinif
    public class Customer : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        // Bir musterinin birden fazla cihazi olabilir (1-N iliski)
        public List<Device> Devices { get; set; } = new();
    }
}
