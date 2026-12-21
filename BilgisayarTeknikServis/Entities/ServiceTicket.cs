using System;
using System.Collections.Generic;
using System.Text;

namespace BilgisayarTeknikServis.Entities
{
    // Teknik servis is emrini ve yapay zeka on teshis sonucunu tutan sinif
    public class ServiceTicket : BaseEntity
    {
        public int DeviceId { get; set; }
        public Device? Device { get; set; }

        public string ProblemDescription { get; set; } = string.Empty;

        // Gemini API tarafindan uretilen on teshis metni
        public string AiDiagnosis { get; set; } = string.Empty;

        public string TechnicianNotes { get; set; } = string.Empty;
        public TicketStatus Status { get; set; } = TicketStatus.Beklemede;

        public decimal LaborCost { get; set; }
        public decimal TotalCost { get; set; }
        public DateTime? CompletedAt { get; set; }

        // Kullanilan yedek parcalar (N-N iliski ara tablosu)
        public List<TicketSparePart> TicketSpareParts { get; set; } = new();
    }
}