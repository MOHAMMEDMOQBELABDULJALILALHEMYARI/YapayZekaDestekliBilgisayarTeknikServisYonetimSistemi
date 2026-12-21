using BilgisayarTeknikServis.Data;
using System.Globalization;

namespace BilgisayarTeknikServis
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            
            // Uygulama genelinde Miladi (Gregorian) takvim ve tarih formatını zorunlu kıl
            CultureInfo culture = new CultureInfo("tr-TR");
            culture.DateTimeFormat.Calendar = new GregorianCalendar();
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            

            // Uygulama baslarken SQLite veritabanini otomatik olustur
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();
            }
            Application.Run(new Form1());
        }
    }
}