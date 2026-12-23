using System.Net.Mail;

namespace KutuphaneSistemi;

public static class UyeKontrol
{
    // Üye formu ve profil ekranı aynı kuralları kullanır.
    public static bool GecerliMi(string eposta, string parola, bool yeniUye)
    {
        if (eposta.Length > 150 || !MailAddress.TryCreate(eposta, out var adres)
            || adres.Address != eposta || !adres.Host.Contains('.') || adres.Host.EndsWith('.')
            || eposta.Contains("..") || eposta.Any(char.IsWhiteSpace))
        {
            MessageBox.Show("Geçerli bir e-posta adresi girin.", "Uyarı");
            return false;
        }

        // Düzenlemede alan tamamen boş bırakılırsa mevcut parola korunur.
        if ((yeniUye || parola.Length > 0) && string.IsNullOrWhiteSpace(parola))
        {
            MessageBox.Show("Parola boş veya sadece boşluklardan oluşamaz.", "Uyarı");
            return false;
        }
        return true;
    }
}
