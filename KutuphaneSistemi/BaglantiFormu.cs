namespace KutuphaneSistemi;

public class BaglantiFormu : Form
{
    readonly TextBox txtHost = new TextBox() { Text = Veritabani.Host, Left = 28, Top = 115, Width = 330 };
    readonly TextBox txtPort = new TextBox() { Text = Veritabani.Port.ToString(), Left = 28, Top = 170, Width = 150 };
    readonly TextBox txtKullanici = new TextBox() { Text = Veritabani.Kullanici, Left = 198, Top = 170, Width = 160 };
    readonly TextBox txtSifre = new TextBox() { Left = 28, Top = 225, Width = 330, UseSystemPasswordChar = true };

    public BaglantiFormu()
    {
        Text = "PostgreSQL Bağlantı Ayarı";
        ClientSize = new Size(386, 324);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Tema.Kagit;
        Font = new Font("Segoe UI", 9.5f);

        Controls.Add(new Label
        {
            Text = "PostgreSQL Bağlantısı", Left = 28, Top = 18, AutoSize = true,
            Font = new Font("Georgia", 15f, FontStyle.Bold), ForeColor = Tema.Orman
        });
        Controls.Add(new Label
        {
            Text = "PostgreSQL parolanızı girin. İlk bağlantıda kütüphane veritabanı otomatik oluşturulur.",
            Left = 28, Top = 50, Width = 335, Height = 40, ForeColor = Tema.Soluk, Font = new Font("Segoe UI", 9f)
        });

        Controls.Add(new Label { Text = "Sunucu (Host)", Left = 28, Top = 95, AutoSize = true, ForeColor = Tema.Soluk });
        Controls.Add(new Label { Text = "Port", Left = 28, Top = 150, AutoSize = true, ForeColor = Tema.Soluk });
        Controls.Add(new Label { Text = "Kullanıcı Adı", Left = 198, Top = 150, AutoSize = true, ForeColor = Tema.Soluk });
        Controls.Add(new Label { Text = "PostgreSQL Parolanız", Left = 28, Top = 205, AutoSize = true, ForeColor = Tema.Soluk });
        Controls.AddRange(new Control[] { txtHost, txtPort, txtKullanici, txtSifre });

        Button btnBaglan = Tema.Dugme("Bağlan", Tema.Orman, BtnBaglan_Click);
        btnBaglan.Location = new Point(28, 266);
        btnBaglan.Width = 220;

        Button btnKapat = Tema.Dugme("Kapat", Color.White);
        btnKapat.DialogResult = DialogResult.Cancel;
        CancelButton = btnKapat;
        btnKapat.Location = new Point(258, 266);
        btnKapat.Width = 100;

        Controls.Add(btnBaglan);
        Controls.Add(btnKapat);
        AcceptButton = btnBaglan;
        ActiveControl = txtSifre;
    }

    private void BtnBaglan_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
        {
            MessageBox.Show("Port için 1–65535 arasında bir sayı girin.", "Uyarı");
            return;
        }
        if (string.IsNullOrWhiteSpace(txtHost.Text) || string.IsNullOrWhiteSpace(txtKullanici.Text) || txtSifre.Text.Length == 0)
        {
            MessageBox.Show("Sunucu, kullanıcı adı ve PostgreSQL parolasını girin.", "Eksik bilgi");
            return;
        }
        Veritabani.Host = txtHost.Text.Trim();
        Veritabani.Port = port;
        Veritabani.Kullanici = txtKullanici.Text.Trim();
        Veritabani.Sifre = txtSifre.Text;
        txtSifre.Clear();
        if (!Veritabani.OtomatikKur(out string hata))
        {
            Veritabani.Sifre = "";
            MessageBox.Show(hata, "Bağlantı kurulamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSifre.Focus();
            return;
        }
        DialogResult = DialogResult.OK;
    }
}
