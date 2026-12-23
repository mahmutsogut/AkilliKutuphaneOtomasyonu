using System.Security.Cryptography;

namespace KutuphaneSistemi;

// Parolayı rastgele bir salt ile özetler. Salt ve özet birlikte saklanır.
public static class ParolaIslemleri
{
    private const string OnEk = "pbkdf2-sha256$";
    private const int Tekrar = 210000;

    public static string Ozetle(string parola)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] ozet = Rfc2898DeriveBytes.Pbkdf2(parola, salt, Tekrar, HashAlgorithmName.SHA256, 32);
        return OnEk + Tekrar + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(ozet);
    }

    public static bool Dogrula(string parola, string kayitliOzet)
    {
        try
        {
            string[] parcalar = kayitliOzet.Split('$');
            if (parcalar.Length != 4 || parcalar[0] != "pbkdf2-sha256") return false;
            if (!int.TryParse(parcalar[1], out int tekrar) || tekrar < 10000 || tekrar > 2000000) return false;
            byte[] salt = Convert.FromBase64String(parcalar[2]);
            byte[] beklenen = Convert.FromBase64String(parcalar[3]);
            if (salt.Length != 16 || beklenen.Length != 32) return false;
            byte[] hesaplanan = Rfc2898DeriveBytes.Pbkdf2(parola, salt, tekrar, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(hesaplanan, beklenen);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
