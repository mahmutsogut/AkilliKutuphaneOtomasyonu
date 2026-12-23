namespace KutuphaneSistemi;

public static class Tema
{
    public static readonly Color Kagit = Color.FromArgb(247, 245, 238);
    public static readonly Color Orman = Color.FromArgb(30, 64, 54);
    public static readonly Color OrmanAcik = Color.FromArgb(49, 92, 78);
    public static readonly Color Murekkep = Color.FromArgb(32, 46, 44);
    public static readonly Color Soluk = Color.FromArgb(95, 108, 102);
    public static readonly Color Cizgi = Color.FromArgb(214, 212, 198);
    public static readonly Color Kirmizi = Color.FromArgb(165, 62, 47);

    public static readonly Color[] KapakRenkleri =
    {
        Color.FromArgb(150, 63, 51),
        Color.FromArgb(48, 86, 73),
        Color.FromArgb(48, 76, 112),
        Color.FromArgb(168, 102, 58),
        Color.FromArgb(102, 80, 121),
        Color.FromArgb(40, 100, 106)
    };

    public static Button Dugme(string yazi, Color? arkaplan = null, EventHandler? tik = null)
    {
        Color renk = arkaplan ?? Orman;
        bool acikZemin = renk == Color.White;
        var b = new Button
        {
            Text = yazi,
            AutoSize = true,
            Height = 36,
            Padding = new Padding(14, 4, 14, 4),
            Margin = new Padding(6, 0, 0, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = renk,
            ForeColor = acikZemin ? Orman : Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        b.FlatAppearance.BorderColor = acikZemin ? Cizgi : renk;
        if (tik != null) b.Click += tik;
        return b;
    }

    public static DataGridView TabloOlustur()
    {
        var dgv = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Cizgi,
            EnableHeadersVisualStyles = false,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 40
        };
        dgv.RowTemplate.MinimumHeight = 38;
        dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 236, 227);
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Orman;
        dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
        dgv.DefaultCellStyle.ForeColor = Murekkep;
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 235, 224);
        dgv.DefaultCellStyle.SelectionForeColor = Murekkep;
        dgv.DefaultCellStyle.Padding = new Padding(5, 4, 5, 4);
        dgv.DataBindingComplete += TabloHazirla;
        return dgv;
    }

    private static void TabloHazirla(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (sender is not DataGridView tablo) return;

        // Numaralar için küçük, kitap ve yazar adları için geniş sütunlar ayır.
        foreach (DataGridViewColumn sutun in tablo.Columns)
        {
            if (sutun.HeaderText == "ID" || sutun.HeaderText == "Stok")
            {
                sutun.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                sutun.MinimumWidth = 48;
            }
            else if (sutun.HeaderText.Contains("Tarihi"))
            {
                sutun.MinimumWidth = 88;
                sutun.DefaultCellStyle.Format = "dd.MM.yyyy";
            }
            else if (sutun.HeaderText == "Durum")
                sutun.MinimumWidth = 86;
            else if (sutun.HeaderText == "Kitap" || sutun.HeaderText == "Kitap Adı")
                sutun.FillWeight = 150;
        }
        tablo.ClearSelection();
    }
}
