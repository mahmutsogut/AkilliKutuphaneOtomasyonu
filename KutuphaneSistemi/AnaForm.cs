using System.Data;
using Npgsql;

namespace KutuphaneSistemi;

public class AnaForm : Form
{
    readonly int _kullaniciId;
    string _kullaniciAd;
    string _kullaniciEposta;
    readonly bool _gorevliMi;

    public bool CikisYapildi { get; private set; } = false;

    readonly FlowLayoutPanel solMenu = new FlowLayoutPanel() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
    readonly Panel icerikAlani = new Panel() { Dock = DockStyle.Fill, BackColor = Tema.Kagit };
    readonly Label lblSayfaBaslik = new Label() { AutoSize = true, Font = new Font("Georgia", 24f, FontStyle.Bold), ForeColor = Tema.Murekkep };
    readonly Label lblSayfaAlt = new Label() { AutoSize = true, Font = new Font("Segoe UI", 9.5f), ForeColor = Tema.Soluk };
    readonly Label lblSolKisi = new Label() { Left = 0, Top = 4, Width = 180, ForeColor = Color.Ivory, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };

    string _aktifSayfa = "Kitaplık";

    private TextBox txtAra = null!;
    private ComboBox cmbTur = null!;
    private CheckBox chkRafta = null!;
    private FlowLayoutPanel kartAlani = null!;
    private DataGridView oduncTablosu = null!;
    private CheckBox chkGeciken = null!;
    private DataGridView kayitTablosu = null!;
    private ComboBox cmbBolum = null!;
    private TextBox txtProfilAd = null!;
    private TextBox txtProfilEposta = null!;
    private TextBox txtProfilParola = null!;

    public AnaForm(int kullaniciId, string kullaniciAd, string kullaniciEposta, string kullaniciRol)
    {
        _kullaniciId = kullaniciId;
        _kullaniciAd = kullaniciAd;
        _kullaniciEposta = kullaniciEposta;
        _gorevliMi = kullaniciRol == "Gorevli";

        Text = $"Kütüphane Sistemi · {_kullaniciAd}";
        Size = new Size(1180, 760);
        MinimumSize = new Size(920, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Tema.Kagit;
        Font = new Font("Segoe UI", 9.5f);

        // Sol menü
        Panel yanPanel = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Tema.Orman, Padding = new Padding(16, 22, 16, 16) };
        Label lblMarka = new Label { Text = "Kütüphane", Dock = DockStyle.Top, Height = 38, ForeColor = Color.Ivory, Font = new Font("Georgia", 21f, FontStyle.Bold) };
        Label lblAltMarka = new Label { Text = "SİSTEMİ", Dock = DockStyle.Top, Height = 36, ForeColor = Color.FromArgb(190, 212, 198), Font = new Font("Segoe UI", 9f, FontStyle.Bold) };

        Panel profilPanel = new Panel { Dock = DockStyle.Bottom, Height = 92 };
        lblSolKisi.Text = _kullaniciAd;
        Label lblRol = new Label { Text = _gorevliMi ? "Görevli (Yönetici)" : "Kütüphane Üyesi", Left = 0, Top = 26, Width = 185, ForeColor = Color.FromArgb(190, 212, 198), Font = new Font("Segoe UI", 8.5f) };
        Button btnCikis = Tema.Dugme("Çıkış Yap", Tema.OrmanAcik, BtnCikis_Click);
        btnCikis.Location = new Point(0, 52);
        btnCikis.Width = 185;
        profilPanel.Controls.AddRange(new Control[] { lblSolKisi, lblRol, btnCikis });

        yanPanel.Controls.Add(solMenu);
        yanPanel.Controls.Add(profilPanel);
        yanPanel.Controls.Add(lblAltMarka);
        yanPanel.Controls.Add(lblMarka);

        // Sağ içerik alanı
        Panel sagPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 18, 24, 18), BackColor = Tema.Kagit };
        Panel ustBaslikPanel = new Panel { Dock = DockStyle.Top, Height = 74 };
        lblSayfaBaslik.Location = new Point(0, 0);
        lblSayfaAlt.Location = new Point(2, 44);
        ustBaslikPanel.Controls.Add(lblSayfaBaslik);
        ustBaslikPanel.Controls.Add(lblSayfaAlt);

        sagPanel.Controls.Add(icerikAlani);
        sagPanel.Controls.Add(ustBaslikPanel);

        Controls.Add(sagPanel);
        Controls.Add(yanPanel);

        Shown += AnaForm_Shown;
    }

    private void AnaForm_Shown(object? sender, EventArgs e)
    {
        SayfaAc("Kitaplık");
    }

    private void BtnCikis_Click(object? sender, EventArgs e)
    {
        CikisYapildi = true;
        Close();
    }

    private void KontrolleriTemizle(Control alan)
    {
        while (alan.Controls.Count > 0)
        {
            alan.Controls[0].Dispose();
        }
    }

    void MenuOlustur()
    {
        KontrolleriTemizle(solMenu);

        MenuDugmesiEkle("Kitaplık");
        MenuDugmesiEkle(_gorevliMi ? "Ödünç ve İade" : "Ödünçlerim");

        if (_gorevliMi)
        {
            MenuDugmesiEkle("Kayıt Yönetimi");
            MenuDugmesiEkle("İade Geçmişi");
        }
        else
        {
            MenuDugmesiEkle("Bilgilerim");
        }
    }

    private void MenuDugmesiEkle(string ad)
    {
        var b = new Button
        {
            Text = "  " + ad,
            Width = 185,
            Height = 42,
            TextAlign = ContentAlignment.MiddleLeft,
            FlatStyle = FlatStyle.Flat,
            BackColor = ad == _aktifSayfa ? Tema.OrmanAcik : Tema.Orman,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10f, ad == _aktifSayfa ? FontStyle.Bold : FontStyle.Regular),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 0, 6)
        };
        b.FlatAppearance.BorderSize = 0;
        b.Tag = ad;
        b.Click += MenuDugmesi_Click;
        solMenu.Controls.Add(b);
    }

    private void MenuDugmesi_Click(object? sender, EventArgs e)
    {
        Button? dugme = sender as Button;
        if (dugme != null && dugme.Tag != null)
        {
            SayfaAc(dugme.Tag.ToString()!);
        }
    }

    void SayfaAc(string sayfa)
    {
        _aktifSayfa = sayfa;
        MenuOlustur();
        KontrolleriTemizle(icerikAlani);
        lblSayfaBaslik.Text = sayfa;

        try
        {
            if (sayfa == "Kitaplık") EkranKitaplik();
            else if (sayfa == "Kayıt Yönetimi") EkranYonetim();
            else if (sayfa == "İade Geçmişi") EkranIadeGecmisi();
            else if (sayfa == "Bilgilerim") EkranBilgilerim();
            else EkranOdunc();
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    // Kitaplık ekranı
    private void KitaplikOzetiniGuncelle()
    {
        int toplamBaslik = Veritabani.SayiGetir("SELECT COUNT(*) FROM kitap");
        int raftakiToplam = Veritabani.SayiGetir("SELECT COALESCE(SUM(stok), 0) FROM kitap");
        int acikOdunc = Veritabani.SayiGetir("SELECT COUNT(*) FROM odunc WHERE iade IS NULL");
        lblSayfaAlt.Text = $"{toplamBaslik} farklı kitap  ·  Rafta toplam {raftakiToplam} adet  ·  Ödünçte {acikOdunc} adet";
    }

    void EkranKitaplik()
    {
        KitaplikOzetiniGuncelle();

        var filtreBar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 54,
            BackColor = Color.White,
            Padding = new Padding(12, 10, 12, 8),
            Margin = new Padding(0, 0, 0, 12)
        };
        txtAra = new TextBox { Width = 230, PlaceholderText = "Kitap veya yazar adı ara..." };
        cmbTur = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbTur.Items.Add("Tüm Türler");
        foreach (DataRow r in Veritabani.TabloGetir("SELECT DISTINCT tur FROM kitap ORDER BY tur").Rows)
            cmbTur.Items.Add(r["tur"].ToString()!);
        cmbTur.SelectedIndex = 0;

        chkRafta = new CheckBox { Text = "Yalnızca raftakiler", AutoSize = true, Padding = new Padding(10, 5, 10, 0), ForeColor = Tema.Murekkep };
        kartAlani = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(0, 14, 0, 10), BackColor = Tema.Kagit };

        txtAra.TextChanged += KatalogFiltresiDegisti;
        cmbTur.SelectedIndexChanged += KatalogFiltresiDegisti;
        chkRafta.CheckedChanged += KatalogFiltresiDegisti;

        filtreBar.Controls.AddRange(new Control[] {
            new Label { Text = "Ara:", AutoSize = true, Padding = new Padding(0, 6, 4, 0), ForeColor = Tema.Soluk, Font = new Font("Segoe UI", 9f, FontStyle.Bold) },
            txtAra, cmbTur, chkRafta
        });

        icerikAlani.Controls.Add(kartAlani);
        icerikAlani.Controls.Add(filtreBar);
        KartlariYukle();
    }

    private void KartlariYukle()
    {

        string sql = @"
            SELECT k.id, k.ad, y.ad AS yazar, k.tur, k.stok
            FROM kitap k
            INNER JOIN yazar y ON y.id = k.yazar_id
            WHERE (k.ad ILIKE @ara OR y.ad ILIKE @ara)
              AND (@tur = 'Tüm Türler' OR k.tur = @tur)
              AND (@rafta = FALSE OR k.stok > 0)
            ORDER BY k.id";

        System.Data.DataTable dt = Veritabani.TabloGetir(sql,
            new NpgsqlParameter("@ara", "%" + txtAra.Text.Trim() + "%"),
            new NpgsqlParameter("@tur", cmbTur.SelectedItem?.ToString() ?? "Tüm Türler"),
            new NpgsqlParameter("@rafta", chkRafta.Checked));

        kartAlani.SuspendLayout();
        KontrolleriTemizle(kartAlani);

        if (dt.Rows.Count == 0)
            kartAlani.Controls.Add(new Label { Text = "Aramanıza uygun kitap bulunamadı.", AutoSize = true, ForeColor = Tema.Soluk, Padding = new Padding(4, 12, 0, 0) });

        foreach (DataRow row in dt.Rows)
            kartAlani.Controls.Add(KitapKartiOlustur(row));

        kartAlani.ResumeLayout();
    }

    private void KatalogFiltresiDegisti(object? sender, EventArgs e)
    {
        try
        {
            KartlariYukle();
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    Panel KitapKartiOlustur(DataRow row)
    {
        int id = Convert.ToInt32(row["id"]);
        string ad = row["ad"].ToString() ?? "";
        string yazar = row["yazar"].ToString() ?? "";
        string tur = row["tur"].ToString() ?? "";
        int stok = Convert.ToInt32(row["stok"]);
        Color kapakRengi = Tema.KapakRenkleri[id % Tema.KapakRenkleri.Length];

        var kart = new Panel
        {
            Width = 212,
            Height = _gorevliMi ? 185 : 235,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 14, 14),
            BorderStyle = BorderStyle.FixedSingle
        };

        Panel ustKapak = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = kapakRengi, Padding = new Padding(12, 10, 12, 8) };
        ustKapak.Controls.Add(new Label
        {
            Text = ad,
            AutoEllipsis = true,
            Dock = DockStyle.Fill,
            ForeColor = Color.Ivory,
            Font = new Font("Georgia", 11.5f, FontStyle.Bold)
        });

        Label lblTur = new Label { Text = tur.ToUpper(), Left = 12, Top = 90, Width = 188, Height = 18, AutoEllipsis = true, ForeColor = Tema.Soluk, Font = new Font("Segoe UI", 8f, FontStyle.Bold) };
        Label lblYazar = new Label { Text = yazar, AutoEllipsis = true, Left = 12, Top = 110, Width = 188, Height = 36, ForeColor = Tema.Murekkep, Font = new Font("Segoe UI", 9.5f) };
        var lblStok = new Label
        {
            Text = stok > 0 ? $"● Rafta {stok} adet var" : "● Şu an ödünçte",
            Left = 12,
            Top = 148,
            AutoSize = true,
            ForeColor = stok > 0 ? Tema.Orman : Tema.Kirmizi,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };

        kart.Controls.AddRange(new Control[] { ustKapak, lblTur, lblYazar, lblStok });

        if (!_gorevliMi)
        {
            Button btnIslem = Tema.Dugme(stok > 0 ? "Ödünç Al (14 Gün)" : "Stokta Yok", stok > 0 ? Tema.Orman : Color.LightGray, BtnOduncAl_Click);
            btnIslem.Tag = row;
            btnIslem.Location = new Point(12, 182);
            btnIslem.Width = 186;
            btnIslem.Height = 34;
            btnIslem.Enabled = stok > 0;
            kart.Controls.Add(btnIslem);
        }

        return kart;
    }

    private void BtnOduncAl_Click(object? sender, EventArgs e)
    {
        try
        {
            Button? dugme = sender as Button;
            DataRow? kitap = dugme?.Tag as DataRow;
            if (kitap == null || _gorevliMi) return;

            int kitapId = Convert.ToInt32(kitap["id"]);
            Veritabani.KomutCalistir("CALL odunc_ver(@kitapId, @uyeId)",
                new NpgsqlParameter("@kitapId", kitapId), new NpgsqlParameter("@uyeId", _kullaniciId));
            MessageBox.Show($"{kitap["ad"]} 14 günlüğüne adınıza ödünç verildi.", "Ödünç Alındı");
            KartlariYukle();
            KitaplikOzetiniGuncelle();
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    // Ödünç ve iade ekranı
    void EkranOdunc()
    {
        lblSayfaAlt.Text = _gorevliMi
            ? "İade almak için bir satır seçin veya ID girin."
            : "Ödünç aldığınız kitaplar ve son iade tarihleriniz.";

        Panel ustBar = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(12, 10, 12, 8) };
        FlowLayoutPanel solGrup = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        FlowLayoutPanel sagGrup = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };

        oduncTablosu = Tema.TabloOlustur();
        chkGeciken = new CheckBox { Text = "Yalnızca gecikenler", AutoSize = true, Padding = new Padding(8, 7, 10, 0) };

        solGrup.Controls.Add(chkGeciken);

        if (_gorevliMi)
        {
            Button btnVer = Tema.Dugme("+ Ödünç Ver", Tema.Orman, BtnOduncVer_Click);

            Button btnIade = Tema.Dugme("İade Al", Tema.Kirmizi, BtnIade_Click);

            sagGrup.Controls.AddRange(new Control[] { btnVer, btnIade });
        }

        chkGeciken.CheckedChanged += GecikenFiltresiDegisti;
        ustBar.Controls.Add(sagGrup);
        ustBar.Controls.Add(solGrup);

        oduncTablosu.CellFormatting += OduncTablosu_CellFormatting;

        Panel tabloKapsayici = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
        tabloKapsayici.Controls.Add(oduncTablosu);
        icerikAlani.Controls.Add(tabloKapsayici);
        icerikAlani.Controls.Add(ustBar);
        OduncleriYukle();
    }

    private void OduncleriYukle()
    {
        string sql;
        if (_gorevliMi)
        {
            sql = @"SELECT o.id AS ""ID"", k.ad AS ""Kitap"", COALESCE(h.ad, 'Silinmiş üye') AS ""Üye"",
                       o.verilme AS ""Veriliş Tarihi"", o.son_iade AS ""Son İade Tarihi"", o.iade AS ""İade Tarihi"",
                       CASE WHEN o.iade IS NOT NULL THEN 'İade Edildi'
                            WHEN o.son_iade < CURRENT_DATE THEN 'Gecikti!'
                            ELSE 'Ödünçte' END AS ""Durum""
                FROM odunc o
                INNER JOIN kitap k ON k.id = o.kitap_id
                LEFT JOIN hesap h ON h.id = o.uye_id
                WHERE (@geciken = FALSE OR (o.iade IS NULL AND o.son_iade < CURRENT_DATE))
                ORDER BY (o.iade IS NULL) DESC, o.id DESC";
        }
        else
        {
            sql = @"SELECT o.id, k.ad AS ""Kitap"",
                       o.verilme AS ""Veriliş Tarihi"", o.son_iade AS ""Son İade Tarihi"", o.iade AS ""İade Tarihi"",
                       CASE WHEN o.iade IS NOT NULL THEN 'İade Edildi'
                            WHEN o.son_iade < CURRENT_DATE THEN 'Gecikti!'
                            ELSE 'Ödünçte' END AS ""Durum""
                FROM odunc o
                INNER JOIN kitap k ON k.id = o.kitap_id
                WHERE o.uye_id = @uyeId
                  AND (@geciken = FALSE OR (o.iade IS NULL AND o.son_iade < CURRENT_DATE))
                ORDER BY (o.iade IS NULL) DESC, o.id DESC";
        }

        oduncTablosu.DataSource = Veritabani.TabloGetir(sql, new NpgsqlParameter("@uyeId", _kullaniciId), new NpgsqlParameter("@geciken", chkGeciken.Checked));

        if (!_gorevliMi && oduncTablosu.Columns.Contains("id")) oduncTablosu.Columns["id"].Visible = false;
    }

    private void BtnOduncVer_Click(object? sender, EventArgs e)
    {
        try
        {
            using var f = new Form
            {
                Text = "Kitap Ödünç Ver",
                Size = new Size(390, 270),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Tema.Kagit,
                Font = new Font("Segoe UI", 9.5f)
            };
            Label lblBaslik = new Label { Text = "Yeni Ödünç Kaydı (14 Gün)", Left = 24, Top = 16, AutoSize = true, Font = new Font("Georgia", 13.5f, FontStyle.Bold), ForeColor = Tema.Orman };
            Label lblK = new Label { Text = "Ödünç Verilecek Kitap", Left = 24, Top = 56, AutoSize = true, ForeColor = Tema.Soluk, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            ComboBox cmbKitap = new ComboBox { Left = 24, Top = 76, Width = 325, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "ad", ValueMember = "id" };
            cmbKitap.DataSource = Veritabani.TabloGetir("SELECT id, ad || ' (Rafta: ' || stok || ' adet)' AS ad FROM kitap WHERE stok > 0 ORDER BY ad");

            Label lblU = new Label { Text = "Teslim Alacak Üye", Left = 24, Top = 116, AutoSize = true, ForeColor = Tema.Soluk, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            ComboBox cmbUye = new ComboBox { Left = 24, Top = 136, Width = 325, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "ad", ValueMember = "id" };
            cmbUye.DataSource = Veritabani.TabloGetir("SELECT id, ad || ' (' || eposta || ')' AS ad FROM hesap WHERE rol = 'Uye' ORDER BY ad");

            Button btnOnay = Tema.Dugme("Ödünç Ver", Tema.Orman);
            btnOnay.DialogResult = DialogResult.OK;
            btnOnay.Location = new Point(24, 180); btnOnay.Width = 195;
            Button btnIptal = Tema.Dugme("İptal", Color.White);
            btnIptal.DialogResult = DialogResult.Cancel;
            btnIptal.Location = new Point(229, 180); btnIptal.Width = 120;

            f.Controls.AddRange(new Control[] { lblBaslik, lblK, cmbKitap, lblU, cmbUye, btnOnay, btnIptal });
            f.AcceptButton = btnOnay;
            f.CancelButton = btnIptal;

            if (f.ShowDialog(this) == DialogResult.OK && cmbKitap.SelectedValue != null && cmbUye.SelectedValue != null)
            {
                Veritabani.KomutCalistir("CALL odunc_ver(@k, @u)",
                    new NpgsqlParameter("@k", Convert.ToInt32(cmbKitap.SelectedValue)),
                    new NpgsqlParameter("@u", Convert.ToInt32(cmbUye.SelectedValue)));
                MessageBox.Show("Kitap 14 günlüğüne ödünç verildi.", "Başarılı");
                OduncleriYukle();
            }
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    private void BtnIade_Click(object? sender, EventArgs e)
    {
        try
        {
            int? id = KayitSec(oduncTablosu, "İade Al", "İade alınacak ödünç kaydının ID numarasını girin:");
            if (id == null) return;
            if (MessageBox.Show($"Ödünç kaydı {id} için iade alınsın mı?", "İade Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            int sonuc = Veritabani.KomutCalistir("UPDATE odunc SET iade = CURRENT_DATE WHERE id = @id AND iade IS NULL", new NpgsqlParameter("@id", id.Value));
            if (sonuc == 0) MessageBox.Show("Bu ID'ye ait açık bir ödünç kaydı bulunamadı.", "Bilgi");
            else MessageBox.Show("İade alındı ve kitap yeniden rafa eklendi.", "İade Tamam");
            OduncleriYukle();
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    private void GecikenFiltresiDegisti(object? sender, EventArgs e)
    {
        try
        {
            OduncleriYukle();
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    private void OduncTablosu_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex >= 0 && oduncTablosu.Columns[e.ColumnIndex].HeaderText == "Durum" && e.Value?.ToString() == "Gecikti!" && e.CellStyle != null)
        {
            e.CellStyle.ForeColor = Tema.Kirmizi;
            e.CellStyle.SelectionForeColor = Tema.Kirmizi;
        }
    }

    // Kayıt yönetimi ekranı
    void EkranYonetim()
    {
        lblSayfaAlt.Text = "Düzenlemek veya silmek için bir satır seçin ya da ID girin.";

        Panel ustBar = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(14, 10, 14, 8) };
        FlowLayoutPanel solGrup = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        FlowLayoutPanel sagGrup = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };

        cmbBolum = new ComboBox { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 4, 0, 0) };
        cmbBolum.Items.AddRange(new object[] { "Kitaplar", "Yazarlar", "Üyeler" });
        cmbBolum.SelectedIndex = 0;

        kayitTablosu = Tema.TabloOlustur();

        Button btnEkle = Tema.Dugme("+ Yeni Ekle", Tema.Orman, BtnYeniKayit_Click);

        Button btnDuzenle = Tema.Dugme("Düzenle", Color.SteelBlue, BtnDuzenle_Click);

        Button btnSil = Tema.Dugme("Sil", Tema.Kirmizi, BtnSil_Click);

        cmbBolum.SelectedIndexChanged += KayitTuruDegisti;

        solGrup.Controls.Add(new Label { Text = "Kayıt Türü:", AutoSize = true, Padding = new Padding(0, 8, 8, 0), ForeColor = Tema.Soluk, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) });
        solGrup.Controls.Add(cmbBolum);
        sagGrup.Controls.AddRange(new Control[] { btnEkle, btnDuzenle, btnSil });

        ustBar.Controls.Add(sagGrup);
        ustBar.Controls.Add(solGrup);

        Panel tabloKapsayici = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
        tabloKapsayici.Controls.Add(kayitTablosu);
        icerikAlani.Controls.Add(tabloKapsayici);
        icerikAlani.Controls.Add(ustBar);
        KayitlariYukle();
    }

    private void KayitlariYukle()
    {
        string bolum = cmbBolum.Text;
        if (bolum == "Kitaplar")
        {
            kayitTablosu.DataSource = Veritabani.TabloGetir(@"
                SELECT k.id AS ""ID"", k.ad AS ""Kitap Adı"", y.ad AS ""Yazar"", k.tur AS ""Tür"", k.stok AS ""Stok""
                FROM kitap k INNER JOIN yazar y ON y.id = k.yazar_id ORDER BY k.id");
        }
        else if (bolum == "Yazarlar")
        {
            kayitTablosu.DataSource = Veritabani.TabloGetir(@"SELECT id AS ""ID"", ad AS ""Yazar Adı"" FROM yazar ORDER BY id");
        }
        else
        {
            kayitTablosu.DataSource = Veritabani.TabloGetir(@"SELECT id AS ""ID"", ad AS ""Ad Soyad"", eposta AS ""E-posta"" FROM hesap WHERE rol = 'Uye' ORDER BY id");
        }
    }

    private void BtnYeniKayit_Click(object? sender, EventArgs e)
    {
        try
        {
            using KayitFormu pencere = new KayitFormu(cmbBolum.Text);
            if (pencere.ShowDialog(this) == DialogResult.OK) KayitlariYukle();
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    private void BtnDuzenle_Click(object? sender, EventArgs e)
    {
        try
        {
            string bolum = cmbBolum.Text;
            int? id = KayitSec(kayitTablosu, "Kayıt Düzenle", $"Düzenlemek istediğiniz kaydın ID numarasını girin ({bolum}):");
            if (id == null) return;

            KayitFormu? pencere = null;
            if (bolum == "Kitaplar")
            {
                System.Data.DataTable dt = Veritabani.TabloGetir("SELECT id, ad, yazar_id, tur, stok FROM kitap WHERE id = @id", new NpgsqlParameter("@id", id.Value));
                if (dt.Rows.Count == 0) { MessageBox.Show("Bu ID ile kitap bulunamadı.", "Uyarı"); return; }
                DataRow r = dt.Rows[0];
                pencere = new KayitFormu(bolum, id.Value, r["ad"].ToString(), Convert.ToInt32(r["yazar_id"]), r["tur"].ToString(), Convert.ToInt32(r["stok"]));
            }
            else if (bolum == "Yazarlar")
            {
                System.Data.DataTable dt = Veritabani.TabloGetir("SELECT id, ad FROM yazar WHERE id = @id", new NpgsqlParameter("@id", id.Value));
                if (dt.Rows.Count == 0) { MessageBox.Show("Bu ID ile yazar bulunamadı.", "Uyarı"); return; }
                pencere = new KayitFormu(bolum, id.Value, dt.Rows[0]["ad"].ToString());
            }
            else
            {
                System.Data.DataTable dt = Veritabani.TabloGetir("SELECT id, ad, eposta FROM hesap WHERE id = @id AND rol = 'Uye'", new NpgsqlParameter("@id", id.Value));
                if (dt.Rows.Count == 0) { MessageBox.Show("Bu ID ile üye bulunamadı.", "Uyarı"); return; }
                pencere = new KayitFormu(bolum, id.Value, dt.Rows[0]["ad"].ToString(), null, dt.Rows[0]["eposta"].ToString());
            }

            using (pencere)
            {
                pencere.ShowDialog(this);
                KayitlariYukle();
            }
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    private void BtnSil_Click(object? sender, EventArgs e)
    {
        try
        {
            string bolum = cmbBolum.Text;
            int? id = KayitSec(kayitTablosu, "Kayıt Sil", $"Silmek istediğiniz kaydın ID numarasını girin ({bolum}):");
            if (id == null) return;

            if (MessageBox.Show($"ID = {id.Value} olan kayıt silinsin mi?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string sql;
            if (bolum == "Kitaplar")
            {
                sql = "DELETE FROM kitap WHERE id = @id";
            }
            else if (bolum == "Yazarlar")
            {
                sql = "DELETE FROM yazar WHERE id = @id";
            }
            else
            {
                sql = "DELETE FROM hesap WHERE id = @id AND rol = 'Uye'";
            }
            int silinen = Veritabani.KomutCalistir(sql, new NpgsqlParameter("@id", id.Value));
            if (silinen == 0) MessageBox.Show("Bu ID ile eşleşen kayıt bulunamadı.", "Uyarı");
            else { MessageBox.Show("Kayıt silindi.", "Bilgi"); KayitlariYukle(); }
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    private void KayitTuruDegisti(object? sender, EventArgs e)
    {
        try
        {
            KayitlariYukle();
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    // İade geçmişi ekranı
    void EkranIadeGecmisi()
    {
        lblSayfaAlt.Text = "İade tarihleri ve gecikme cezaları (günlük 5 TL).";
        DataGridView dgv = Tema.TabloOlustur();
        dgv.DataSource = Veritabani.TabloGetir(@"
            SELECT ih.odunc_id AS ""ID"",
                   k.ad AS ""Kitap"",
                   COALESCE(h.ad, 'Silinmiş üye') AS ""Üye"",
                   ih.geciken_gun AS ""Geciken Gün"",
                   ih.ceza_tutari AS ""Ceza Tutarı (TL)"",
                   ih.kayit_zamani AS ""İade İşlem Zamanı""
            FROM iade_hareketi ih
            INNER JOIN odunc o ON o.id = ih.odunc_id
            INNER JOIN kitap k ON k.id = o.kitap_id
            LEFT JOIN hesap h ON h.id = o.uye_id
            ORDER BY ih.kayit_zamani DESC");

        Panel kapsayici = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0) };
        kapsayici.Controls.Add(dgv);
        icerikAlani.Controls.Add(kapsayici);
    }

    // Üye profil ekranı
    void EkranBilgilerim()
    {
        lblSayfaAlt.Text = "Ad soyad, e-posta ve parola bilgilerinizi buradan güncelleyebilirsiniz.";

        var kart = new Panel
        {
            Location = new Point(0, 12),
            Width = 460,
            Height = 320,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(24)
        };

        txtProfilAd = new TextBox { Left = 28, Top = 52, Width = 390, Text = _kullaniciAd };
        txtProfilEposta = new TextBox { Left = 28, Top = 118, Width = 390, Text = _kullaniciEposta };
        txtProfilParola = new TextBox { Left = 28, Top = 184, Width = 390, UseSystemPasswordChar = true, PlaceholderText = "Değiştirmek istemiyorsanız boş bırakın" };

        kart.Controls.Add(new Label { Text = "Ad Soyad", Left = 28, Top = 30, AutoSize = true, ForeColor = Tema.Soluk, Font = new Font("Segoe UI", 9f, FontStyle.Bold) });
        kart.Controls.Add(txtProfilAd);
        kart.Controls.Add(new Label { Text = "E-posta Adresi", Left = 28, Top = 96, AutoSize = true, ForeColor = Tema.Soluk, Font = new Font("Segoe UI", 9f, FontStyle.Bold) });
        kart.Controls.Add(txtProfilEposta);
        kart.Controls.Add(new Label { Text = "Yeni Parola (İsteğe Bağlı)", Left = 28, Top = 162, AutoSize = true, ForeColor = Tema.Soluk, Font = new Font("Segoe UI", 9f, FontStyle.Bold) });
        kart.Controls.Add(txtProfilParola);

        Button btnKaydet = Tema.Dugme("Bilgilerimi Güncelle", Tema.Orman, BtnProfilKaydet_Click);
        btnKaydet.Location = new Point(28, 238);
        btnKaydet.Width = 220;
        btnKaydet.Height = 40;
        kart.Controls.Add(btnKaydet);

        icerikAlani.Controls.Add(kart);
    }

    private void BtnProfilKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            string yeniAd = txtProfilAd.Text.Trim();
            string yeniEposta = txtProfilEposta.Text.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(yeniAd))
            {
                MessageBox.Show("Ad soyad alanı boş bırakılamaz.", "Uyarı");
                return;
            }
            if (!UyeKontrol.GecerliMi(yeniEposta, txtProfilParola.Text, false))
                return;

            Veritabani.KomutCalistir(
                "UPDATE hesap SET ad = @ad, eposta = @eposta, parola = CASE WHEN @parola = '' THEN parola ELSE @parola END WHERE id = @id",
                new NpgsqlParameter("@id", _kullaniciId), new NpgsqlParameter("@ad", yeniAd), new NpgsqlParameter("@eposta", yeniEposta),
                new NpgsqlParameter("@parola", string.IsNullOrEmpty(txtProfilParola.Text) ? "" : ParolaIslemleri.Ozetle(txtProfilParola.Text)));

            _kullaniciAd = yeniAd;
            _kullaniciEposta = yeniEposta;
            lblSolKisi.Text = _kullaniciAd;
            Text = $"Kütüphane Sistemi · {_kullaniciAd}";
            txtProfilParola.Clear();
            MessageBox.Show("Bilgileriniz başarıyla güncellendi!", "Güncellendi");
        }
        catch (Exception ex)
        {
            HataGoster(ex);
        }
    }

    int? KayitSec(DataGridView tablo, string baslik, string mesaj)
    {
        if (tablo.SelectedRows.Count == 1)
            return Convert.ToInt32(tablo.SelectedRows[0].Cells["ID"].Value);

        // Satır seçilmediyse kayıt numarasıyla da işlem yapılabilir.
        using var f = new Form
        {
            Text = baslik,
            Size = new Size(370, 195),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = Tema.Kagit,
            Font = new Font("Segoe UI", 9.5f)
        };
        Label lbl = new Label { Text = mesaj, Left = 22, Top = 18, Width = 315, Height = 38, ForeColor = Tema.Murekkep };
        NumericUpDown num = new NumericUpDown { Left = 22, Top = 62, Width = 310, Minimum = 1, Maximum = 999999, Value = 1 };
        Button btnTamam = Tema.Dugme("Devam Et", Tema.Orman);
        btnTamam.DialogResult = DialogResult.OK;
        btnTamam.Location = new Point(22, 104); btnTamam.Width = 175;
        Button btnIptal = Tema.Dugme("İptal", Color.White);
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(207, 104); btnIptal.Width = 125;

        f.Controls.AddRange(new Control[] { lbl, num, btnTamam, btnIptal });
        f.AcceptButton = btnTamam;
        f.CancelButton = btnIptal;
        if (f.ShowDialog(this) == DialogResult.OK)
        {
            return (int)num.Value;
        }
        return null;
    }

    private static void HataGoster(Exception hata)
    {
        string mesaj = hata.Message;
        PostgresException? postgresHatasi = hata as PostgresException;
        if (postgresHatasi != null)
        {
            if (postgresHatasi.SqlState == "23503")
                mesaj = "Bu kayıt başka bir tabloda kullanıldığı için silinemez.";
            else if (postgresHatasi.SqlState == "23505")
                mesaj = "Bu e-posta adresi zaten başka bir hesapta kayıtlı.";
            else
                mesaj = postgresHatasi.MessageText;
        }
        MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
