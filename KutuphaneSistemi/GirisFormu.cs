using Npgsql;
namespace KutuphaneSistemi;

public class GirisFormu : Form
{
    public int KullaniciId { get; private set; }
    public string KullaniciAd { get; private set; } = "";
    public string KullaniciEposta { get; private set; } = "";
    public string KullaniciRol { get; private set; } = "";

    readonly TextBox txtEposta = new TextBox() { Left = 35, Top = 115, Width = 280 };
    readonly TextBox txtParola = new TextBox() { Left = 35, Top = 175, Width = 280, UseSystemPasswordChar = true };

    public GirisFormu()
    {
        Text = "Kütüphane Sistemi · Giriş";
        Size = new Size(620, 380);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Tema.Kagit;
        Font = new Font("Segoe UI", 10f);

        Panel solPanel = new Panel { Dock = DockStyle.Left, Width = 240, BackColor = Tema.Orman, Padding = new Padding(24, 36, 20, 20) };
        solPanel.Controls.Add(new Label
        {
            Text = "Kütüphane\nSistemi", Left = 24, Top = 38, Width = 195, Height = 85,
            Font = new Font("Georgia", 22f, FontStyle.Bold), ForeColor = Color.Ivory
        });
        solPanel.Controls.Add(new Label
        {
            Text = "Kitap kataloğu, ödünç takibi ve yönetim paneli.",
            Left = 24, Top = 136, Width = 190, Height = 55,
            Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(220, 232, 224)
        });

        Panel sagPanel = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Kagit };
        sagPanel.Controls.Add(new Label
        {
            Text = "Hoş Geldiniz", Left = 35, Top = 36, AutoSize = true,
            Font = new Font("Georgia", 20f, FontStyle.Bold), ForeColor = Tema.Murekkep
        });
        sagPanel.Controls.Add(new Label { Text = "E-posta Adresi", Left = 35, Top = 92, AutoSize = true, ForeColor = Tema.Soluk, Font = new Font("Segoe UI", 9f, FontStyle.Bold) });
        sagPanel.Controls.Add(new Label { Text = "Parola", Left = 35, Top = 152, AutoSize = true, ForeColor = Tema.Soluk, Font = new Font("Segoe UI", 9f, FontStyle.Bold) });
        sagPanel.Controls.Add(txtEposta);
        sagPanel.Controls.Add(txtParola);

        Button btnGiris = Tema.Dugme("Giriş Yap", Tema.Orman, BtnGiris_Click);
        btnGiris.Location = new Point(35, 225);
        btnGiris.Width = 280;
        btnGiris.Height = 40;
        sagPanel.Controls.Add(btnGiris);

        Controls.Add(sagPanel);
        Controls.Add(solPanel);
        AcceptButton = btnGiris;
        ActiveControl = txtEposta;
    }

    private void BtnGiris_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtEposta.Text) || string.IsNullOrWhiteSpace(txtParola.Text))
        {
            MessageBox.Show("Kütüphane hesabınızın e-posta adresini ve parolasını girin.", "Eksik bilgi");
            return;
        }
        try
        {
            System.Data.DataTable dt = Veritabani.TabloGetir(
                "SELECT id, ad, eposta, rol, parola FROM hesap WHERE LOWER(eposta) = LOWER(@eposta)",
                new NpgsqlParameter("@eposta", txtEposta.Text.Trim()));

            if (dt.Rows.Count == 0 || !ParolaIslemleri.Dogrula(txtParola.Text, dt.Rows[0]["parola"].ToString() ?? ""))
            {
                MessageBox.Show("E-posta veya parola hatalı.", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            KullaniciId = Convert.ToInt32(dt.Rows[0]["id"]);
            KullaniciAd = dt.Rows[0]["ad"].ToString() ?? "";
            KullaniciEposta = dt.Rows[0]["eposta"].ToString() ?? "";
            KullaniciRol = dt.Rows[0]["rol"].ToString() ?? "Uye";
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Giriş hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
