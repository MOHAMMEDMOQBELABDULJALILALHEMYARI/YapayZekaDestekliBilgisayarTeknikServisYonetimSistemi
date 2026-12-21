using System;
using System.Collections.Generic;
using System.Text;

namespace BilgisayarTeknikServis.Entities
{
    // Servis kaydinin durumunu belirleyen sabit degerler
    public enum TicketStatus
    {
        Beklemede = 0,       // Kayit alindi, islem bekliyor
        Inceleniyor = 1,     // Teknisyen tarafindan inceleniyor
        ParcaBekliyor = 2,   // Yedek parca bekleniyor
        Tamamlandi = 3,      // Onarim tamamlandi
        TeslimEdildi = 4     // Cihaz musteriye teslim edildi
    }
}