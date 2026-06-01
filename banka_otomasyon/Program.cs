using System;
using System.Windows.Forms;

namespace banka_otomasyon
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // PROGRAMIN AÇILMASINI SAĞLAYAN KRİTİK SATIR GERİ GELDİ!
            Application.Run(new AnaForm());
        }
    }
}