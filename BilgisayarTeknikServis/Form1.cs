using System;
using System.Windows.Forms;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;

namespace BilgisayarTeknikServis
{
    // Ana yonetim ekrani: Tum modullere erisimi saglayan RibbonForm sinifi
    public partial class Form1 : RibbonForm
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Musteriler ekranini acan olay metodu
        private void btnCustomers_ItemClick(object sender, ItemClickEventArgs e)
        {
            MessageBox.Show("Müşteriler modülü açılıyor...", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Cihazlar ekranini acan olay metodu
        private void btnDevices_ItemClick(object sender, ItemClickEventArgs e)
        {
            MessageBox.Show("Cihazlar modülü açılıyor...", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Yedek parca stok ekranini acan olay metodu
        private void btnSpareParts_ItemClick(object sender, ItemClickEventArgs e)
        {
            MessageBox.Show("Yedek Parçalar modülü açılıyor...", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Servis kayitlari ve AI on teshis ekranini acan olay metodu
        private void btnTickets_ItemClick(object sender, ItemClickEventArgs e)
        {
            MessageBox.Show("Servis Kayıtları modülü açılıyor...", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}