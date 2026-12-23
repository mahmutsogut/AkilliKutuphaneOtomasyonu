using System.Data;
using Npgsql;

namespace KutuphaneSistemi;

public static class Veritabani
{
    public static string Host = "localhost";
    public static int Port = 5432;
    public static string Kullanici = "postgres";
    public static string Sifre = "";
    public static string VeritabaniAdi = "kutuphane_sistemi_v2";

    public static string BaglantiCumlesi
    {
        get { return BaglantiOlustur(VeritabaniAdi); }
    }

    private static string BaglantiOlustur(string veritabaniAdi)
    {
        NpgsqlConnectionStringBuilder ayarlar = new NpgsqlConnectionStringBuilder();
        ayarlar.Host = Host;
        ayarlar.Port = Port;
        ayarlar.Database = veritabaniAdi;
        ayarlar.Username = Kullanici;
        ayarlar.Password = Sifre;
        ayarlar.Timeout = 5;
        return ayarlar.ConnectionString;
    }

    public static bool OtomatikKur(out string hataMesaji)
    {
        hataMesaji = "";
        try
        {
            string adminBaglanti = BaglantiOlustur("postgres");
            using (NpgsqlConnection adminConn = new NpgsqlConnection(adminBaglanti))
            {
                adminConn.Open();
                using NpgsqlCommand cmd = new NpgsqlCommand("SELECT COUNT(*) FROM pg_database WHERE datname = @ad", adminConn);
                cmd.Parameters.AddWithValue("@ad", VeritabaniAdi);

                long varMi = (long)(cmd.ExecuteScalar() ?? 0L);
                if (varMi == 0)
                {
                    string guvenliAd = new NpgsqlCommandBuilder().QuoteIdentifier(VeritabaniAdi);
                    using NpgsqlCommand olustur = new NpgsqlCommand("CREATE DATABASE " + guvenliAd, adminConn);
                    olustur.ExecuteNonQuery();
                }
            }

            using (NpgsqlConnection conn = new NpgsqlConnection(BaglantiCumlesi))
            {
                conn.Open();
                using NpgsqlCommand kontrol = new NpgsqlCommand(
                    "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'kitap'", conn);
                long tabloSayisi = (long)(kontrol.ExecuteScalar() ?? 0L);

                if (tabloSayisi == 0)
                {
                    string sqlYolu = Path.Combine(AppContext.BaseDirectory, "Veritabani", "kurulum.sql");
                    string sqlKod = File.ReadAllText(sqlYolu);
                    using NpgsqlCommand kurCmd = new NpgsqlCommand(sqlKod, conn);
                    kurCmd.ExecuteNonQuery();
                }
            }
            GuncellemeleriUygula();
            return true;
        }
        catch (PostgresException ex) when (ex.SqlState == "28P01" || ex.SqlState == "28000")
        {
            hataMesaji = "PostgreSQL kullanıcı adınızı ve parolanızı kontrol edin.";
            return false;
        }
        catch (PostgresException ex) when (ex.SqlState == "42501")
        {
            hataMesaji = "Bu hesabın yetkisi yetersiz. İlk kurulum için veritabanı oluşturma yetkisi olan bir PostgreSQL hesabı kullanın.";
            return false;
        }
        catch (Exception ex)
        {
            hataMesaji = ex.Message;
            return false;
        }
    }

    private static void GuncellemeleriUygula()
    {
        using NpgsqlConnection conn = new NpgsqlConnection(BaglantiCumlesi);
        conn.Open();
        using NpgsqlTransaction islem = conn.BeginTransaction();
        using (NpgsqlCommand hazirla = new NpgsqlCommand(@"
            SELECT pg_advisory_xact_lock(3112026);
            CREATE TABLE IF NOT EXISTS uygulama_surum (surum INT PRIMARY KEY);", conn, islem))
        {
            hazirla.ExecuteNonQuery();
        }

        using NpgsqlCommand kontrol = new NpgsqlCommand("SELECT COALESCE(MAX(surum), 0) FROM uygulama_surum", conn, islem);
        int surum = Convert.ToInt32(kontrol.ExecuteScalar());
        if (surum < 1)
        {
            string yol = Path.Combine(AppContext.BaseDirectory, "Veritabani", "guncelleme.sql");
            using NpgsqlCommand guncelle = new NpgsqlCommand(File.ReadAllText(yol), conn, islem);
            guncelle.ExecuteNonQuery();
            using NpgsqlCommand ilkSurum = new NpgsqlCommand("INSERT INTO uygulama_surum(surum) VALUES (1)", conn, islem);
            ilkSurum.ExecuteNonQuery();
        }

        if (surum < 2)
        {
            // Eski parola alanı en fazla 50 karakterdi. Uygulamanın ürettiği özetler daha uzundur.
            // Böylece özetle aynı metinle başlayan eski parolalar da bir kez dönüştürülür.
            List<(int Id, string Parola)> hesaplar = new List<(int, string)>();
            using (NpgsqlCommand oku = new NpgsqlCommand("SELECT id, parola FROM hesap WHERE char_length(parola) <= 50 FOR UPDATE", conn, islem))
            using (NpgsqlDataReader okuyucu = oku.ExecuteReader())
            {
                while (okuyucu.Read())
                    hesaplar.Add((okuyucu.GetInt32(0), okuyucu.GetString(1)));
            }
            foreach (var hesap in hesaplar)
            {
                using NpgsqlCommand yaz = new NpgsqlCommand("UPDATE hesap SET parola=@parola WHERE id=@id", conn, islem);
                yaz.Parameters.AddWithValue("@parola", ParolaIslemleri.Ozetle(hesap.Parola));
                yaz.Parameters.AddWithValue("@id", hesap.Id);
                yaz.ExecuteNonQuery();
            }
            using NpgsqlCommand kaydet = new NpgsqlCommand("INSERT INTO uygulama_surum(surum) VALUES (2)", conn, islem);
            kaydet.ExecuteNonQuery();
        }
        islem.Commit();
    }

    public static DataTable TabloGetir(string sql, params NpgsqlParameter[] parametreler)
    {
        DataTable tablo = new DataTable();
        using NpgsqlConnection conn = new NpgsqlConnection(BaglantiCumlesi);
        conn.Open();
        using NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddRange(parametreler);

        using NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd);
        adapter.Fill(tablo);
        return tablo;
    }

    public static int SayiGetir(string sql, params NpgsqlParameter[] parametreler)
    {
        using NpgsqlConnection conn = new NpgsqlConnection(BaglantiCumlesi);
        conn.Open();
        using NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddRange(parametreler);

        object? sonuc = cmd.ExecuteScalar();
        if (sonuc == null || sonuc == DBNull.Value)
        {
            return 0;
        }
        return Convert.ToInt32(sonuc);
    }

    public static int KomutCalistir(string sql, params NpgsqlParameter[] parametreler)
    {
        using NpgsqlConnection conn = new NpgsqlConnection(BaglantiCumlesi);
        conn.Open();
        using NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddRange(parametreler);

        return cmd.ExecuteNonQuery();
    }
}
