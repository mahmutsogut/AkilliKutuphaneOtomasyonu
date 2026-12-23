namespace KutuphaneSistemi;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // PostgreSQL parolası her açılışta bir kez istenir.
        using (var baglanti = new BaglantiFormu())
        {
            if (baglanti.ShowDialog() != DialogResult.OK)
                return;
        }

        // Giriş ve ana pencere döngüsü
        while (true)
        {
            using var giris = new GirisFormu();
            if (giris.ShowDialog() != DialogResult.OK)
                break;

            using var anaForm = new AnaForm(giris.KullaniciId, giris.KullaniciAd, giris.KullaniciEposta, giris.KullaniciRol);
            Application.Run(anaForm);

            if (!anaForm.CikisYapildi)
                break;
        }
    }
}
