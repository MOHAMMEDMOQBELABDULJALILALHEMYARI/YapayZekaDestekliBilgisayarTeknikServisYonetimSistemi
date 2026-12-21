using System;
using System.Collections.Generic;
using System.Text;

namespace BilgisayarTeknikServis.Entities
{
    // Teknik serviste kullanilan yedek parca stok sinifi
    public class SparePart : BaseEntity
    {
        public string PartName { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public decimal UnitPrice { get; set; }

        public List<TicketSparePart> TicketSpareParts { get; set; } = new();
    }
}
