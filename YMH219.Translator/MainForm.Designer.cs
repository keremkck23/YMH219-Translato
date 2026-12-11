#nullable enable

namespace YMH219.Translator;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    // Menü çubuğu
    private MenuStrip menuStrip = null!;
    private ToolStripMenuItem mnuDosya = null!;
    private ToolStripMenuItem mnuDisaAktarTxt = null!;
    private ToolStripMenuItem mnuDisaAktarJson = null!;
    private ToolStripSeparator mnuDosyaAyrac1 = null!;
    private ToolStripMenuItem mnuGecmisiTemizle = null!;
    private ToolStripSeparator mnuDosyaAyrac2 = null!;
    private ToolStripMenuItem mnuCikis = null!;
    private ToolStripMenuItem mnuHizliDiller = null!;
    private ToolStripMenuItem mnuYardim = null!;
    private ToolStripMenuItem mnuApiBilgisi = null!;
    private ToolStripMenuItem mnuHakkinda = null!;

    // Üst dil seçim çubuğu
    private Panel pnlUstBar = null!;
    private Label lblKaynakDil = null!;
    private ComboBox cmbKaynakDil = null!;
    private Button btnDilDegistir = null!;
    private Label lblHedefDil = null!;
    private ComboBox cmbHedefDil = null!;
    private Button btnCevir = null!;
    private Button btnIptal = null!;
    private ProgressBar progressBar = null!;

    // Orta çeviri alanı
    private TableLayoutPanel tblCeviriAlani = null!;
    private Panel pnlKaynakKart = null!;
    private Label lblKaynakBaslik = null!;
    private TextBox txtKaynakMetin = null!;
    private Label lblKarakterSayaci = null!;
    private Button btnYapistir = null!;
    private Button btnTemizle = null!;

    private Panel pnlHedefKart = null!;
    private Label lblHedefBaslik = null!;
    private TextBox txtHedefMetin = null!;
    private Label lblEslesmePuani = null!;
    private Button btnKopyala = null!;
    private Button btnSesliOku = null!;
    private Button btnSesiDurdur = null!;

    // Alt alan (Alternatifler + Geçmiş)
    private TableLayoutPanel tblAltAlan = null!;
    private GroupBox grpAlternatifler = null!;
    private ListBox lstAlternatifler = null!;
    private Label lblAlternatifIpucu = null!;

    private GroupBox grpGecmis = null!;
    private Panel pnlGecmisAraclar = null!;
    private TextBox txtGecmisAra = null!;
    private Button btnGecmisDisaAktar = null!;
    private Button btnGecmisSil = null!;
    private DataGridView dgvGecmis = null!;

    // Durum çubuğu
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblDurum = null!;
    private ToolStripStatusLabel lblSure = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        var anaArkaPlan = Color.FromArgb(244, 246, 250);
        var kartArkaPlan = Color.White;
        var birincilRenk = Color.FromArgb(30, 64, 175);
        var ikincilMetin = Color.FromArgb(71, 85, 105);
        var baslikFont = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        var metinFont = new Font("Segoe UI", 11F, FontStyle.Regular);
        var kucukFont = new Font("Segoe UI", 9F, FontStyle.Regular);

        menuStrip = new MenuStrip();
        mnuDosya = new ToolStripMenuItem("Dosya");
        mnuDisaAktarTxt = new ToolStripMenuItem("Geçmişi Dışa Aktar (.txt)...");
        mnuDisaAktarJson = new ToolStripMenuItem("Geçmişi Dışa Aktar (.json)...");
        mnuDosyaAyrac1 = new ToolStripSeparator();
        mnuGecmisiTemizle = new ToolStripMenuItem("Tüm Geçmişi Temizle");
        mnuDosyaAyrac2 = new ToolStripSeparator();
        mnuCikis = new ToolStripMenuItem("Çıkış");

        mnuHizliDiller = new ToolStripMenuItem("Hızlı Diller");
        mnuYardim = new ToolStripMenuItem("Yardım");
        mnuApiBilgisi = new ToolStripMenuItem("API Bilgisi");
        mnuHakkinda = new ToolStripMenuItem("Hakkında");

        mnuDosya.DropDownItems.AddRange(
        [
            mnuDisaAktarTxt,
            mnuDisaAktarJson,
            mnuDosyaAyrac1,
            mnuGecmisiTemizle,
            mnuDosyaAyrac2,
            mnuCikis
        ]);
        mnuYardim.DropDownItems.AddRange([mnuApiBilgisi, mnuHakkinda]);
        menuStrip.Items.AddRange([mnuDosya, mnuHizliDiller, mnuYardim]);
        menuStrip.BackColor = Color.White;
        menuStrip.Dock = DockStyle.Top;

        // Üst Dil & Aksiyon Çubuğu
        pnlUstBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 64,
            BackColor = Color.White,
            Padding = new Padding(14, 12, 14, 12)
        };

        lblKaynakDil = new Label
        {
            Text = "Kaynak Dil:",
            AutoSize = true,
            Font = kucukFont,
            ForeColor = ikincilMetin,
            Location = new Point(16, 22)
        };

        cmbKaynakDil = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5F),
            Location = new Point(88, 18),
            Size = new Size(185, 28)
        };

        btnDilDegistir = new Button
        {
            Text = "⇄",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            Location = new Point(282, 16),
            Size = new Size(42, 30),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(241, 245, 249),
            ForeColor = birincilRenk,
            Cursor = Cursors.Hand
        };
        btnDilDegistir.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);

        lblHedefDil = new Label
        {
            Text = "Hedef Dil:",
            AutoSize = true,
            Font = kucukFont,
            ForeColor = ikincilMetin,
            Location = new Point(334, 22)
        };

        cmbHedefDil = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5F),
            Location = new Point(400, 18),
            Size = new Size(185, 28)
        };

        btnCevir = new Button
        {
            Text = "Çevir (Ctrl+Enter)",
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
            Location = new Point(602, 15),
            Size = new Size(148, 32),
            FlatStyle = FlatStyle.Flat,
            BackColor = birincilRenk,
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        btnCevir.FlatAppearance.BorderSize = 0;

        btnIptal = new Button
        {
            Text = "İptal",
            Font = kucukFont,
            Location = new Point(758, 15),
            Size = new Size(70, 32),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(254, 226, 226),
            ForeColor = Color.FromArgb(185, 28, 28),
            Enabled = false,
            Cursor = Cursors.Hand
        };
        btnIptal.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);

        progressBar = new ProgressBar
        {
            Location = new Point(840, 21),
            Size = new Size(170, 20),
            Style = ProgressBarStyle.Marquee,
            MarqueeAnimationSpeed = 28,
            Visible = false,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        pnlUstBar.Controls.AddRange(
        [
            lblKaynakDil, cmbKaynakDil, btnDilDegistir,
            lblHedefDil, cmbHedefDil, btnCevir, btnIptal, progressBar
        ]);

        // Orta Çeviri Alanı (2 Eşit Sütun)
        tblCeviriAlani = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 260,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(12, 10, 12, 6),
            BackColor = anaArkaPlan
        };
        tblCeviriAlani.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblCeviriAlani.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblCeviriAlani.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Kaynak Metin Kartı
        pnlKaynakKart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = kartArkaPlan,
            Padding = new Padding(12),
            Margin = new Padding(4)
        };

        lblKaynakBaslik = new Label
        {
            Text = "Kaynak Metin",
            Font = baslikFont,
            ForeColor = Color.FromArgb(15, 23, 42),
            Dock = DockStyle.Top,
            Height = 24
        };

        txtKaynakMetin = new TextBox
        {
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font = metinFont,
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            MaxLength = 500,
            PlaceholderText = "Çevirmek istediğiniz kelime veya cümleyi buraya yazın..."
        };

        var pnlKaynakAlt = new Panel { Dock = DockStyle.Bottom, Height = 34, Padding = new Padding(0, 6, 0, 0) };
        lblKarakterSayaci = new Label
        {
            Text = "0 / 500 karakter",
            Font = kucukFont,
            ForeColor = ikincilMetin,
            AutoSize = true,
            Location = new Point(0, 10)
        };
        btnYapistir = new Button
        {
            Text = "Yapıştır",
            Font = kucukFont,
            Size = new Size(76, 26),
            FlatStyle = FlatStyle.Flat,
            Dock = DockStyle.Right,
            Cursor = Cursors.Hand
        };
        btnTemizle = new Button
        {
            Text = "Temizle",
            Font = kucukFont,
            Size = new Size(76, 26),
            FlatStyle = FlatStyle.Flat,
            Dock = DockStyle.Right,
            Cursor = Cursors.Hand
        };
        pnlKaynakAlt.Controls.AddRange([lblKarakterSayaci, btnTemizle, btnYapistir]);

        pnlKaynakKart.Controls.Add(txtKaynakMetin);
        pnlKaynakKart.Controls.Add(pnlKaynakAlt);
        pnlKaynakKart.Controls.Add(lblKaynakBaslik);

        // Hedef Metin Kartı
        pnlHedefKart = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = kartArkaPlan,
            Padding = new Padding(12),
            Margin = new Padding(4)
        };

        lblHedefBaslik = new Label
        {
            Text = "Çeviri Sonucu",
            Font = baslikFont,
            ForeColor = birincilRenk,
            Dock = DockStyle.Top,
            Height = 24
        };

        txtHedefMetin = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Font = metinFont,
            BackColor = Color.FromArgb(248, 250, 252),
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            PlaceholderText = "Çeviri sonucu burada görünecektir..."
        };

        var pnlHedefAlt = new Panel { Dock = DockStyle.Bottom, Height = 34, Padding = new Padding(0, 6, 0, 0) };
        lblEslesmePuani = new Label
        {
            Text = "",
            Font = kucukFont,
            ForeColor = Color.FromArgb(22, 163, 74),
            AutoSize = true,
            Location = new Point(0, 10)
        };
        btnKopyala = new Button
        {
            Text = "Kopyala",
            Font = kucukFont,
            Size = new Size(76, 26),
            FlatStyle = FlatStyle.Flat,
            Dock = DockStyle.Right,
            Cursor = Cursors.Hand
        };
        btnSesliOku = new Button
        {
            Text = "🔊 Oku",
            Font = kucukFont,
            Size = new Size(76, 26),
            FlatStyle = FlatStyle.Flat,
            Dock = DockStyle.Right,
            Cursor = Cursors.Hand
        };
        btnSesiDurdur = new Button
        {
            Text = "Durdur",
            Font = kucukFont,
            Size = new Size(68, 26),
            FlatStyle = FlatStyle.Flat,
            Dock = DockStyle.Right,
            Enabled = false,
            Cursor = Cursors.Hand
        };
        pnlHedefAlt.Controls.AddRange([lblEslesmePuani, btnSesiDurdur, btnSesliOku, btnKopyala]);

        pnlHedefKart.Controls.Add(txtHedefMetin);
        pnlHedefKart.Controls.Add(pnlHedefAlt);
        pnlHedefKart.Controls.Add(lblHedefBaslik);

        tblCeviriAlani.Controls.Add(pnlKaynakKart, 0, 0);
        tblCeviriAlani.Controls.Add(pnlHedefKart, 1, 0);

        // Alt Alan (Sözlük Alternatifleri + Çeviri Geçmişi)
        tblAltAlan = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(12, 4, 12, 8),
            BackColor = anaArkaPlan
        };
        tblAltAlan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        tblAltAlan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        tblAltAlan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        grpAlternatifler = new GroupBox
        {
            Text = "Sözlük Alternatifleri / Öneriler",
            Font = baslikFont,
            Dock = DockStyle.Fill,
            BackColor = kartArkaPlan,
            Padding = new Padding(8),
            Margin = new Padding(4)
        };

        lstAlternatifler = new ListBox
        {
            Dock = DockStyle.Fill,
            Font = kucukFont,
            BorderStyle = BorderStyle.FixedSingle,
            IntegralHeight = false
        };

        lblAlternatifIpucu = new Label
        {
            Text = "Çift tıklayarak alternatifi hedef alana aktarabilirsiniz.",
            Font = new Font("Segoe UI", 8.2F, FontStyle.Italic),
            ForeColor = ikincilMetin,
            Dock = DockStyle.Bottom,
            Height = 20
        };

        grpAlternatifler.Controls.Add(lstAlternatifler);
        grpAlternatifler.Controls.Add(lblAlternatifIpucu);

        grpGecmis = new GroupBox
        {
            Text = "Çeviri Geçmişi",
            Font = baslikFont,
            Dock = DockStyle.Fill,
            BackColor = kartArkaPlan,
            Padding = new Padding(8),
            Margin = new Padding(4)
        };

        pnlGecmisAraclar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 34,
            Padding = new Padding(0, 2, 0, 6)
        };

        txtGecmisAra = new TextBox
        {
            PlaceholderText = "Geçmişte ara...",
            Font = kucukFont,
            Location = new Point(0, 3),
            Size = new Size(220, 24)
        };

        btnGecmisDisaAktar = new Button
        {
            Text = "Dışa Aktar",
            Font = kucukFont,
            Size = new Size(86, 26),
            FlatStyle = FlatStyle.Flat,
            Dock = DockStyle.Right,
            Cursor = Cursors.Hand
        };

        btnGecmisSil = new Button
        {
            Text = "Seçiliyi Sil",
            Font = kucukFont,
            Size = new Size(86, 26),
            FlatStyle = FlatStyle.Flat,
            Dock = DockStyle.Right,
            Cursor = Cursors.Hand
        };

        pnlGecmisAraclar.Controls.AddRange([txtGecmisAra, btnGecmisSil, btnGecmisDisaAktar]);

        dgvGecmis = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Font = kucukFont
        };

        grpGecmis.Controls.Add(dgvGecmis);
        grpGecmis.Controls.Add(pnlGecmisAraclar);

        tblAltAlan.Controls.Add(grpAlternatifler, 0, 0);
        tblAltAlan.Controls.Add(grpGecmis, 1, 0);

        // Durum Çubuğu
        statusStrip = new StatusStrip { BackColor = Color.White };
        lblDurum = new ToolStripStatusLabel
        {
            Text = "Hazır — Çeviri yapmak için metin girip 'Çevir' butonuna tıklayın.",
            Spring = true,
            TextAlign = ContentAlignment.MiddleLeft
        };
        lblSure = new ToolStripStatusLabel
        {
            Text = "API: MyMemory",
            ForeColor = ikincilMetin
        };
        statusStrip.Items.AddRange([lblDurum, lblSure]);

        // Form Yapılandırması
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = anaArkaPlan;
        ClientSize = new Size(1040, 700);
        MinimumSize = new Size(880, 620);
        KeyPreview = true;
        MainMenuStrip = menuStrip;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Çok Dilli Sözlük ve Çeviri Uygulaması";

        Controls.Add(tblAltAlan);
        Controls.Add(tblCeviriAlani);
        Controls.Add(pnlUstBar);
        Controls.Add(menuStrip);
        Controls.Add(statusStrip);
        ResumeLayout(false);
        PerformLayout();
    }
}
