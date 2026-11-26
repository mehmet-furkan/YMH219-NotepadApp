namespace NotepadApp;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        menuStrip = new MenuStrip();
        menuDosya = new ToolStripMenuItem();
        menuYeni = new ToolStripMenuItem();
        menuKaydet = new ToolStripMenuItem();
        menuDisaAktar = new ToolStripMenuItem();
        menuAyrac1 = new ToolStripSeparator();
        menuYenidenYukle = new ToolStripMenuItem();
        menuAyrac2 = new ToolStripSeparator();
        menuCikis = new ToolStripMenuItem();
        menuYardim = new ToolStripMenuItem();
        menuHakkinda = new ToolStripMenuItem();
        statusStrip = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        lblDosyaYolu = new ToolStripStatusLabel();
        splitContainer = new SplitContainer();
        lstNotlar = new ListBox();
        lblNotSayisi = new Label();
        txtArama = new TextBox();
        lblArama = new Label();
        txtIcerik = new RichTextBox();
        pnlUst = new TableLayoutPanel();
        lblBaslik = new Label();
        txtBaslik = new TextBox();
        lblKategori = new Label();
        cmbKategori = new ComboBox();
        lblTarih = new Label();
        pnlButonlar = new FlowLayoutPanel();
        btnYeni = new Button();
        btnKaydet = new Button();
        btnSil = new Button();
        btnDisaAktar = new Button();
        menuStrip.SuspendLayout();
        statusStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
        splitContainer.Panel1.SuspendLayout();
        splitContainer.Panel2.SuspendLayout();
        splitContainer.SuspendLayout();
        pnlUst.SuspendLayout();
        pnlButonlar.SuspendLayout();
        SuspendLayout();
        //
        // menuStrip
        //
        menuStrip.Items.AddRange(new ToolStripItem[] { menuDosya, menuYardim });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(984, 24);
        menuStrip.TabIndex = 0;
        //
        // menuDosya
        //
        menuDosya.DropDownItems.AddRange(new ToolStripItem[] { menuYeni, menuKaydet, menuDisaAktar, menuAyrac1, menuYenidenYukle, menuAyrac2, menuCikis });
        menuDosya.Name = "menuDosya";
        menuDosya.Text = "&Dosya";
        //
        // menuYeni
        //
        menuYeni.Name = "menuYeni";
        menuYeni.ShortcutKeys = Keys.Control | Keys.N;
        menuYeni.Text = "&Yeni Not";
        menuYeni.Click += btnYeni_Click;
        //
        // menuKaydet
        //
        menuKaydet.Name = "menuKaydet";
        menuKaydet.ShortcutKeys = Keys.Control | Keys.S;
        menuKaydet.Text = "&Kaydet";
        menuKaydet.Click += btnKaydet_Click;
        //
        // menuDisaAktar
        //
        menuDisaAktar.Name = "menuDisaAktar";
        menuDisaAktar.ShortcutKeys = Keys.Control | Keys.E;
        menuDisaAktar.Text = "&Dışa Aktar (.txt)...";
        menuDisaAktar.Click += btnDisaAktar_Click;
        //
        // menuYenidenYukle
        //
        menuYenidenYukle.Name = "menuYenidenYukle";
        menuYenidenYukle.ShortcutKeys = Keys.F5;
        menuYenidenYukle.Text = "Dosyadan &Yeniden Yükle";
        menuYenidenYukle.Click += menuYenidenYukle_Click;
        //
        // menuCikis
        //
        menuCikis.Name = "menuCikis";
        menuCikis.Text = "Çı&kış";
        menuCikis.Click += menuCikis_Click;
        //
        // menuYardim
        //
        menuYardim.DropDownItems.AddRange(new ToolStripItem[] { menuHakkinda });
        menuYardim.Name = "menuYardim";
        menuYardim.Text = "&Yardım";
        //
        // menuHakkinda
        //
        menuHakkinda.Name = "menuHakkinda";
        menuHakkinda.Text = "&Hakkında";
        menuHakkinda.Click += menuHakkinda_Click;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum, lblDosyaYolu });
        statusStrip.Location = new Point(0, 589);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(984, 22);
        statusStrip.TabIndex = 2;
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblDosyaYolu
        //
        lblDosyaYolu.ForeColor = SystemColors.GrayText;
        lblDosyaYolu.Name = "lblDosyaYolu";
        lblDosyaYolu.Text = "";
        //
        // splitContainer
        //
        splitContainer.Dock = DockStyle.Fill;
        splitContainer.Location = new Point(0, 24);
        splitContainer.Name = "splitContainer";
        splitContainer.Size = new Size(984, 565);
        splitContainer.SplitterDistance = 300;
        splitContainer.TabIndex = 1;
        //
        // splitContainer.Panel1
        //
        splitContainer.Panel1.Controls.Add(lstNotlar);
        splitContainer.Panel1.Controls.Add(lblNotSayisi);
        splitContainer.Panel1.Controls.Add(txtArama);
        splitContainer.Panel1.Controls.Add(lblArama);
        splitContainer.Panel1.Padding = new Padding(8);
        //
        // splitContainer.Panel2
        //
        splitContainer.Panel2.Controls.Add(txtIcerik);
        splitContainer.Panel2.Controls.Add(pnlUst);
        splitContainer.Panel2.Controls.Add(pnlButonlar);
        splitContainer.Panel2.Padding = new Padding(8);
        //
        // lblArama
        //
        lblArama.Dock = DockStyle.Top;
        lblArama.Name = "lblArama";
        lblArama.Size = new Size(284, 20);
        lblArama.Text = "Ara (başlık, içerik, kategori):";
        //
        // txtArama
        //
        txtArama.Dock = DockStyle.Top;
        txtArama.Name = "txtArama";
        txtArama.PlaceholderText = "Aramak için yazın...";
        txtArama.Size = new Size(284, 23);
        txtArama.TabIndex = 0;
        txtArama.TextChanged += txtArama_TextChanged;
        //
        // lstNotlar
        //
        lstNotlar.Dock = DockStyle.Fill;
        lstNotlar.IntegralHeight = false;
        lstNotlar.ItemHeight = 15;
        lstNotlar.Name = "lstNotlar";
        lstNotlar.TabIndex = 1;
        lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
        //
        // lblNotSayisi
        //
        lblNotSayisi.Dock = DockStyle.Bottom;
        lblNotSayisi.ForeColor = SystemColors.GrayText;
        lblNotSayisi.Name = "lblNotSayisi";
        lblNotSayisi.Size = new Size(284, 22);
        lblNotSayisi.Text = "0 not";
        lblNotSayisi.TextAlign = ContentAlignment.MiddleLeft;
        //
        // pnlUst
        //
        pnlUst.ColumnCount = 4;
        pnlUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        pnlUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        pnlUst.Controls.Add(lblBaslik, 0, 0);
        pnlUst.Controls.Add(txtBaslik, 1, 0);
        pnlUst.Controls.Add(lblKategori, 2, 0);
        pnlUst.Controls.Add(cmbKategori, 3, 0);
        pnlUst.Controls.Add(lblTarih, 0, 1);
        pnlUst.SetColumnSpan(lblTarih, 4);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.RowCount = 2;
        pnlUst.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        pnlUst.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        pnlUst.Size = new Size(664, 58);
        //
        // lblBaslik
        //
        lblBaslik.Anchor = AnchorStyles.Left;
        lblBaslik.AutoSize = true;
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Text = "Başlık:";
        //
        // txtBaslik
        //
        txtBaslik.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtBaslik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        txtBaslik.MaxLength = 120;
        txtBaslik.Name = "txtBaslik";
        txtBaslik.TabIndex = 2;
        txtBaslik.TextChanged += Duzenlendi;
        //
        // lblKategori
        //
        lblKategori.Anchor = AnchorStyles.Left;
        lblKategori.AutoSize = true;
        lblKategori.Name = "lblKategori";
        lblKategori.Text = "Kategori:";
        //
        // cmbKategori
        //
        cmbKategori.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbKategori.Items.AddRange(new object[] { "Genel", "Ders", "İş", "Kişisel", "Fikir" });
        cmbKategori.Name = "cmbKategori";
        cmbKategori.TabIndex = 3;
        cmbKategori.Text = "Genel";
        cmbKategori.TextChanged += Duzenlendi;
        //
        // lblTarih
        //
        lblTarih.Anchor = AnchorStyles.Left;
        lblTarih.AutoSize = true;
        lblTarih.ForeColor = SystemColors.GrayText;
        lblTarih.Name = "lblTarih";
        lblTarih.Text = "Yeni not";
        //
        // txtIcerik
        //
        txtIcerik.AcceptsTab = true;
        txtIcerik.Dock = DockStyle.Fill;
        txtIcerik.Font = new Font("Consolas", 11F);
        txtIcerik.Name = "txtIcerik";
        txtIcerik.TabIndex = 4;
        txtIcerik.Text = "";
        txtIcerik.TextChanged += Duzenlendi;
        //
        // pnlButonlar
        //
        pnlButonlar.Controls.Add(btnYeni);
        pnlButonlar.Controls.Add(btnKaydet);
        pnlButonlar.Controls.Add(btnSil);
        pnlButonlar.Controls.Add(btnDisaAktar);
        pnlButonlar.Dock = DockStyle.Bottom;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(0, 6, 0, 0);
        pnlButonlar.Size = new Size(664, 44);
        //
        // btnYeni
        //
        btnYeni.Name = "btnYeni";
        btnYeni.Size = new Size(110, 32);
        btnYeni.TabIndex = 5;
        btnYeni.Text = "Yeni Not";
        btnYeni.Click += btnYeni_Click;
        //
        // btnKaydet
        //
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(110, 32);
        btnKaydet.TabIndex = 6;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnSil
        //
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(110, 32);
        btnSil.TabIndex = 7;
        btnSil.Text = "Sil";
        btnSil.Click += btnSil_Click;
        //
        // btnDisaAktar
        //
        btnDisaAktar.Name = "btnDisaAktar";
        btnDisaAktar.Size = new Size(140, 32);
        btnDisaAktar.TabIndex = 8;
        btnDisaAktar.Text = "Dışa Aktar (.txt)";
        btnDisaAktar.Click += btnDisaAktar_Click;
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(984, 611);
        Controls.Add(splitContainer);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(720, 420);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Not Defteri";
        FormClosing += AnaForm_FormClosing;
        Load += AnaForm_Load;
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        splitContainer.Panel1.ResumeLayout(false);
        splitContainer.Panel1.PerformLayout();
        splitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
        splitContainer.ResumeLayout(false);
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip;
    private ToolStripMenuItem menuDosya;
    private ToolStripMenuItem menuYeni;
    private ToolStripMenuItem menuKaydet;
    private ToolStripMenuItem menuDisaAktar;
    private ToolStripSeparator menuAyrac1;
    private ToolStripMenuItem menuYenidenYukle;
    private ToolStripSeparator menuAyrac2;
    private ToolStripMenuItem menuCikis;
    private ToolStripMenuItem menuYardim;
    private ToolStripMenuItem menuHakkinda;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblDurum;
    private ToolStripStatusLabel lblDosyaYolu;
    private SplitContainer splitContainer;
    private ListBox lstNotlar;
    private Label lblNotSayisi;
    private TextBox txtArama;
    private Label lblArama;
    private RichTextBox txtIcerik;
    private TableLayoutPanel pnlUst;
    private Label lblBaslik;
    private TextBox txtBaslik;
    private Label lblKategori;
    private ComboBox cmbKategori;
    private Label lblTarih;
    private FlowLayoutPanel pnlButonlar;
    private Button btnYeni;
    private Button btnKaydet;
    private Button btnSil;
    private Button btnDisaAktar;
}
