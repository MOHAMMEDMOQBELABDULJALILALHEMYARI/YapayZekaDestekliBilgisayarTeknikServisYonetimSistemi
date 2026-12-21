using System;
using System.Collections.Generic;
using System.Text;

namespace BilgisayarTeknikServis.Entities
{
    // Servis kaydi ile yedek parca arasindaki cok-a-cok (N-N) iliski tablosu
    public class TicketSparePart
    {
        public int ServiceTicketId { get; set; }
        public ServiceTicket? ServiceTicket { get; set; }

        public int SparePartId { get; set; }
        public SparePart? SparePart { get; set; }

        public int Quantity { get; set; } = 1;
        public decimal UnitPriceAtUse { get; set; }
    }
}