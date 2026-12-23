using Npgsql;
using System.Data;

namespace KutuphaneSistemi;

public class KayitFormu : Form
{
    readonly string _bolum;
    readonly int? _id;
    readonly int? _yazarId;
    readonly int _ilkStok;

    readonly TextBox txtAd = new TextBox() { Left = 28, Top = 82, Width = 320 };
    readonly ComboBox cmbYazar = new ComboBox() { Left = 28, Top = 142, Width = 320, DropDownStyle = ComboBoxStyle.DropDownList };
    readonly TextBox txtTurVeyaEposta = new TextBox() { Left = 28, Top = 202, Width = 320 };
    readonly NumericUpDown numStok = new NumericUpDown() { Left = 28, Top = 262, Width = 120, Minimum = 0, Maximum = 999, Value = 1 };
    readonly TextBox txtParola = new TextBox() { Left = 28, Top = 202, Width = 320, UseSystemPasswordChar = true };

    public KayitFormu(string bolum, int? id = null, string? ad = null, int? yazarId = null, string? turVeyaEposta = null, int stok = 1)
    {
        _bolum = bolum;
        _id = id;
        _yazarId = yazarId;
        _ilkStok = stok;

        bool yeni = id == null;
        string tekil;
        if (bolum == "Kitaplar") tekil = "Kitap";
        else if (bolum == "Yazarlar") tekil = "Yazar";
        else tekil = "Üye";
        Text = yeni ? $"Yeni {tekil} Ekle" : $"{tekil} Bilgilerini Düzenle";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Tema.Kagit;
        Font = new Font("Segoe UI", 9.5f);

        Controls.Add(new Label
        {
            Text = Text, Left = 28, Top = 18, AutoSize = true,
            Font = new Font("Georgia", 15f, FontStyle.Bold), ForeColor = Tema.Orman
        });

        txtAd.Text = ad ?? "";
        int butonY;

        if (bolum == "Kitaplar")
        {
            Size = new Size(395, 385);
            Controls.Add(Etiket("Kitap Adı", 60));
            Controls.Add(txtAd);

            Controls.Add(Etiket("Yazar", 120));
            cmbYazar.DisplayMember = "ad";
            cmbYazar.ValueMember = "id";
            cmbYazar.DataSource = Veritabani.TabloGetir("SELECT id, ad FROM yazar ORDER BY ad");
            Controls.Add(cmbYazar);

            Controls.Add(Etiket("Tür (Örn: Roman, Öykü)", 180));
            txtTurVeyaEposta.Text = turVeyaEposta ?? "";
            Controls.Add(txtTurVeyaEposta);

            Controls.Add(Etiket("Stok Adedi", 240));
            numStok.Maximum = Math.Max(999, stok);
            numStok.Value = stok;
            Controls.Add(numStok);

            butonY = 300;
        }
        else if (bolum == "Yazarlar")
        {
            Size = new Size(395, 210);
            Controls.Add(Etiket("Yazar Adı Soyadı", 60));
            Controls.Add(txtAd);
            butonY = 122;
        }
        else
        {
            Size = new Size(395, 325);
            Controls.Add(Etiket("Ad Soyad", 60));
            Controls.Add(txtAd);

            Controls.Add(Etiket("E-posta Adresi", 120));
            txtTurVeyaEposta.Top = 142;
            txtTurVeyaEposta.Text = turVeyaEposta ?? "";
            Controls.Add(txtTurVeyaEposta);

            Controls.Add(Etiket(yeni ? "Parola" : "Yeni parola (boşsa değişmez)", 180));
            txtParola.Top = 202;
            Controls.Add(txtParola);

            butonY = 242;
        }

        Button btnKaydet = Tema.Dugme("Kaydet", Tema.Orman, BtnKaydet_Click);
        btnKaydet.Location = new Point(28, butonY);
        btnKaydet.Width = 200;

        Button btnIptal = Tema.Dugme("İptal", Color.White);
        btnIptal.DialogResult = DialogResult.Cancel;
        CancelButton = btnIptal;
        btnIptal.Location = new Point(238, butonY);
        btnIptal.Width = 110;

        Controls.Add(btnKaydet);
        Controls.Add(btnIptal);
        AcceptButton = btnKaydet;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // Yazar listesinin forma bağlanmasını bekle, sonra kitabın kendi yazarını seç.
        if (_bolum == "Kitaplar" && _yazarId.HasValue)
            cmbYazar.SelectedValue = _yazarId.Value;
    }

    static Label Etiket(string metin, int y)
    {
        return new Label
        {
            Text = metin, Left = 28, Top = y, AutoSize = true,
            ForeColor = Tema.Soluk, Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        string ad = txtAd.Text.Trim();
        if (string.IsNullOrWhiteSpace(ad))
        {
            MessageBox.Show("Ad alanı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (_bolum == "Kitaplar")
            {
                if (cmbYazar.SelectedValue == null || string.IsNullOrWhiteSpace(txtTurVeyaEposta.Text))
                {
                    MessageBox.Show("Lütfen yazar ve tür bilgilerini doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_id == null)
                    Veritabani.KomutCalistir("INSERT INTO kitap(ad, yazar_id, tur, stok) VALUES (@a, @y, @t, @s)",
                        new NpgsqlParameter("@a", ad), new NpgsqlParameter("@y", Convert.ToInt32(cmbYazar.SelectedValue)), new NpgsqlParameter("@t", txtTurVeyaEposta.Text.Trim()), new NpgsqlParameter("@s", (int)numStok.Value));
                else
                {
                    // Stok alanı değişmediyse ödünç veya iade sonrası güncel sayıyı koru.
                    // Stok elle değiştirildiyse yalnızca ilk değer hâlâ geçerliyse kaydet.
                    int sonuc = Veritabani.KomutCalistir(@"
                        UPDATE kitap SET ad=@a, yazar_id=@y, tur=@t,
                            stok=CASE WHEN @s=@ilk THEN stok ELSE @s END
                        WHERE id=@id AND (@s=@ilk OR stok=@ilk)",
                        new NpgsqlParameter("@id", _id.Value), new NpgsqlParameter("@a", ad),
                        new NpgsqlParameter("@y", Convert.ToInt32(cmbYazar.SelectedValue)),
                        new NpgsqlParameter("@t", txtTurVeyaEposta.Text.Trim()),
                        new NpgsqlParameter("@s", (int)numStok.Value), new NpgsqlParameter("@ilk", _ilkStok));
                    if (sonuc == 0)
                    {
                        MessageBox.Show("Stok değişti veya kitap silindi. Değişiklikler kaydedilmedi. Güncel listeden tekrar seçin.", "Kayıt değişti");
                        DialogResult = DialogResult.Cancel;
                        return;
                    }
                }
            }
            else if (_bolum == "Yazarlar")
            {
                if (_id == null)
                    Veritabani.KomutCalistir("INSERT INTO yazar(ad) VALUES (@a)", new NpgsqlParameter("@a", ad));
                else
                    Veritabani.KomutCalistir("UPDATE yazar SET ad=@a WHERE id=@id", new NpgsqlParameter("@id", _id.Value), new NpgsqlParameter("@a", ad));
            }
            else
            {
                string eposta = txtTurVeyaEposta.Text.Trim().ToLowerInvariant();
                if (!UyeKontrol.GecerliMi(eposta, txtParola.Text, _id == null))
                    return;

                if (_id == null)
                {
                    string parola = ParolaIslemleri.Ozetle(txtParola.Text);
                    Veritabani.KomutCalistir("INSERT INTO hesap(ad, eposta, parola, rol) VALUES (@a, @e, @p, 'Uye')",
                        new NpgsqlParameter("@a", ad), new NpgsqlParameter("@e", eposta), new NpgsqlParameter("@p", parola));
                }
                else
                {
                    Veritabani.KomutCalistir(
                        "UPDATE hesap SET ad=@a, eposta=@e, parola=CASE WHEN @p='' THEN parola ELSE @p END WHERE id=@id AND rol='Uye'",
                        new NpgsqlParameter("@id", _id.Value), new NpgsqlParameter("@a", ad), new NpgsqlParameter("@e", eposta),
                        new NpgsqlParameter("@p", string.IsNullOrEmpty(txtParola.Text) ? "" : ParolaIslemleri.Ozetle(txtParola.Text)));
                }
            }

            DialogResult = DialogResult.OK;
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            MessageBox.Show("Bu e-posta adresi zaten kayıtlı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kayıt sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
