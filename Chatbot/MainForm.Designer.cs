namespace Chatbot;

partial class MainForm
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
        tblUst = new TableLayoutPanel();
        lblModel = new Label();
        cmbModel = new ComboBox();
        btnYenile = new Button();
        btnKaydet = new Button();
        btnAc = new Button();
        btnTemizle = new Button();
        lblSistem = new Label();
        txtSistem = new TextBox();
        rtbSohbet = new RichTextBox();
        tblAlt = new TableLayoutPanel();
        txtMesaj = new TextBox();
        btnGonder = new Button();
        btnIptal = new Button();
        durumCubugu = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        tblUst.SuspendLayout();
        tblAlt.SuspendLayout();
        durumCubugu.SuspendLayout();
        SuspendLayout();
        //
        // tblUst
        //
        tblUst.ColumnCount = 6;
        tblUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblUst.Controls.Add(lblModel, 0, 0);
        tblUst.Controls.Add(cmbModel, 1, 0);
        tblUst.Controls.Add(btnYenile, 2, 0);
        tblUst.Controls.Add(btnKaydet, 3, 0);
        tblUst.Controls.Add(btnAc, 4, 0);
        tblUst.Controls.Add(btnTemizle, 5, 0);
        tblUst.Controls.Add(lblSistem, 0, 1);
        tblUst.Controls.Add(txtSistem, 1, 1);
        tblUst.SetColumnSpan(txtSistem, 5);
        tblUst.Dock = DockStyle.Top;
        tblUst.Name = "tblUst";
        tblUst.Padding = new Padding(8, 8, 8, 4);
        tblUst.RowCount = 2;
        tblUst.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tblUst.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tblUst.Size = new Size(784, 88);
        tblUst.TabIndex = 2;
        //
        // lblModel
        //
        lblModel.Anchor = AnchorStyles.Left;
        lblModel.AutoSize = true;
        lblModel.Name = "lblModel";
        lblModel.Text = "Model:";
        //
        // cmbModel
        //
        cmbModel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbModel.Name = "cmbModel";
        cmbModel.TabIndex = 0;
        //
        // btnYenile
        //
        btnYenile.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnYenile.AutoSize = true;
        btnYenile.Name = "btnYenile";
        btnYenile.Size = new Size(84, 29);
        btnYenile.TabIndex = 1;
        btnYenile.Text = "Yenile";
        btnYenile.UseVisualStyleBackColor = true;
        btnYenile.Click += btnYenile_Click;
        //
        // btnKaydet
        //
        btnKaydet.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnKaydet.AutoSize = true;
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(84, 29);
        btnKaydet.TabIndex = 2;
        btnKaydet.Text = "Kaydet";
        btnKaydet.UseVisualStyleBackColor = true;
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnAc
        //
        btnAc.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnAc.AutoSize = true;
        btnAc.Name = "btnAc";
        btnAc.Size = new Size(84, 29);
        btnAc.TabIndex = 3;
        btnAc.Text = "Aç";
        btnAc.UseVisualStyleBackColor = true;
        btnAc.Click += btnAc_Click;
        //
        // btnTemizle
        //
        btnTemizle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnTemizle.AutoSize = true;
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(84, 29);
        btnTemizle.TabIndex = 4;
        btnTemizle.Text = "Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += btnTemizle_Click;
        //
        // lblSistem
        //
        lblSistem.Anchor = AnchorStyles.Left;
        lblSistem.AutoSize = true;
        lblSistem.Name = "lblSistem";
        lblSistem.Text = "Bot rolü:";
        //
        // txtSistem
        //
        txtSistem.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtSistem.Name = "txtSistem";
        txtSistem.TabIndex = 5;
        txtSistem.Text = "Sen yardımsever bir ders asistanısın. Türkçe, kısa ve anlaşılır yanıtlar ver.";
        //
        // rtbSohbet
        //
        rtbSohbet.BackColor = Color.White;
        rtbSohbet.BorderStyle = BorderStyle.None;
        rtbSohbet.Dock = DockStyle.Fill;
        rtbSohbet.Font = new Font("Segoe UI", 10.5F);
        rtbSohbet.Name = "rtbSohbet";
        rtbSohbet.ReadOnly = true;
        rtbSohbet.TabIndex = 1;
        rtbSohbet.TabStop = false;
        rtbSohbet.Text = "";
        //
        // tblAlt
        //
        tblAlt.ColumnCount = 2;
        tblAlt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblAlt.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblAlt.Controls.Add(txtMesaj, 0, 0);
        tblAlt.Controls.Add(btnGonder, 1, 0);
        tblAlt.Controls.Add(btnIptal, 1, 1);
        tblAlt.SetRowSpan(txtMesaj, 2);
        tblAlt.Dock = DockStyle.Bottom;
        tblAlt.Name = "tblAlt";
        tblAlt.Padding = new Padding(8, 4, 8, 4);
        tblAlt.RowCount = 2;
        tblAlt.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tblAlt.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tblAlt.Size = new Size(784, 84);
        tblAlt.TabIndex = 0;
        //
        // txtMesaj
        //
        txtMesaj.Dock = DockStyle.Fill;
        txtMesaj.Font = new Font("Segoe UI", 10.5F);
        txtMesaj.Multiline = true;
        txtMesaj.Name = "txtMesaj";
        txtMesaj.PlaceholderText = "Mesajınızı yazın (Enter: gönder, Shift+Enter: yeni satır)";
        txtMesaj.ScrollBars = ScrollBars.Vertical;
        txtMesaj.TabIndex = 0;
        txtMesaj.KeyDown += txtMesaj_KeyDown;
        //
        // btnGonder
        //
        btnGonder.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnGonder.AutoSize = true;
        btnGonder.Name = "btnGonder";
        btnGonder.Size = new Size(84, 29);
        btnGonder.TabIndex = 1;
        btnGonder.Text = "Gönder";
        btnGonder.UseVisualStyleBackColor = true;
        btnGonder.Click += btnGonder_Click;
        //
        // btnIptal
        //
        btnIptal.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnIptal.AutoSize = true;
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(84, 29);
        btnIptal.TabIndex = 2;
        btnIptal.Text = "İptal";
        btnIptal.UseVisualStyleBackColor = true;
        btnIptal.Enabled = false;
        btnIptal.Click += btnIptal_Click;
        //
        // durumCubugu
        //
        durumCubugu.Items.AddRange(new ToolStripItem[] { lblDurum });
        durumCubugu.Name = "durumCubugu";
        durumCubugu.Size = new Size(784, 22);
        durumCubugu.TabIndex = 3;
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır.";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 561);
        Controls.Add(rtbSohbet);
        Controls.Add(tblUst);
        Controls.Add(tblAlt);
        Controls.Add(durumCubugu);
        MinimumSize = new Size(600, 400);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Chatbot";
        FormClosing += MainForm_FormClosing;
        Load += MainForm_Load;
        tblUst.ResumeLayout(false);
        tblUst.PerformLayout();
        tblAlt.ResumeLayout(false);
        tblAlt.PerformLayout();
        durumCubugu.ResumeLayout(false);
        durumCubugu.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel tblUst;
    private Label lblModel;
    private ComboBox cmbModel;
    private Button btnYenile;
    private Button btnKaydet;
    private Button btnAc;
    private Button btnTemizle;
    private Label lblSistem;
    private TextBox txtSistem;
    private RichTextBox rtbSohbet;
    private TableLayoutPanel tblAlt;
    private TextBox txtMesaj;
    private Button btnGonder;
    private Button btnIptal;
    private StatusStrip durumCubugu;
    private ToolStripStatusLabel lblDurum;
}
