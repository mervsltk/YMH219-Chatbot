using Chatbot.Models;
using Chatbot.Services;

namespace Chatbot;

/// <summary>Sohbet penceresi. Yalnızca arayüzle ilgilenir; sohbet mantığı IChatServisi'ndedir.</summary>
public partial class MainForm : Form
{
    private const string DosyaFiltresi = "Sohbet kaydı (*.sohbet.json)|*.sohbet.json|JSON (*.json)|*.json";

    private readonly IChatServisi _chatServisi;
    private readonly GecmisDosyaServisi _dosyaServisi;
    private CancellationTokenSource? _iptalKaynagi;

    public MainForm(IChatServisi chatServisi, GecmisDosyaServisi dosyaServisi)
    {
        InitializeComponent();
        _chatServisi = chatServisi;
        _dosyaServisi = dosyaServisi;
    }

    private async void MainForm_Load(object? sender, EventArgs e) => await ModelleriYukleAsync();

    private async void btnYenile_Click(object? sender, EventArgs e) => await ModelleriYukleAsync();

    private async void btnGonder_Click(object? sender, EventArgs e) => await MesajGonderAsync();

    private void btnIptal_Click(object? sender, EventArgs e) => _iptalKaynagi?.Cancel();

    private async void txtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        // Enter gönderir, Shift+Enter yeni satıra geçer.
        if (e.KeyCode != Keys.Enter || e.Shift)
            return;

        e.SuppressKeyPress = true;
        if (btnGonder.Enabled)
            await MesajGonderAsync();
    }

    private async Task ModelleriYukleAsync()
    {
        string oncekiSecim = cmbModel.Text;
        MesgulAyarla(true, "Modeller alınıyor...");
        try
        {
            List<string> modeller = await _chatServisi.ModelleriGetirAsync(_iptalKaynagi!.Token);

            cmbModel.Items.Clear();
            cmbModel.Items.AddRange(modeller.ToArray());
            if (modeller.Count == 0)
            {
                DurumYaz("Kurulu model yok. Komut satırında \"ollama pull llama3.2\" çalıştırın.", hata: true);
                return;
            }

            cmbModel.SelectedIndex = Math.Max(0, modeller.IndexOf(oncekiSecim));
            DurumYaz($"Hazır. {modeller.Count} model bulundu.");
        }
        catch (ChatServisiException ex)
        {
            DurumYaz(ex.Message, hata: true);
        }
        catch (OperationCanceledException)
        {
            DurumYaz("İptal edildi.");
        }
        finally
        {
            MesgulAyarla(false);
        }
    }

    private async Task MesajGonderAsync()
    {
        string metin = txtMesaj.Text.Trim();
        if (metin.Length == 0)
        {
            DurumYaz("Önce bir mesaj yazın.", hata: true);
            return;
        }

        _chatServisi.Model = cmbModel.Text;
        _chatServisi.SistemTalimati = txtSistem.Text;

        MesajEkle(ChatMesaji.KullaniciRolu, metin);
        txtMesaj.Clear();
        MesgulAyarla(true, "Bot yazıyor...");
        try
        {
            string yanit = await _chatServisi.MesajGonderAsync(metin, _iptalKaynagi!.Token);
            MesajEkle(ChatMesaji.BotRolu, yanit);
            DurumYaz("Hazır.");
        }
        catch (ChatServisiException ex)
        {
            GonderilemeyenMesajiGeriAl(metin);
            DurumYaz(ex.Message, hata: true);
            MessageBox.Show(this, ex.Message, "Mesaj gönderilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (OperationCanceledException)
        {
            GonderilemeyenMesajiGeriAl(metin);
            DurumYaz("Mesaj iptal edildi.");
        }
        finally
        {
            MesgulAyarla(false);
            txtMesaj.Focus();
        }
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        if (_chatServisi.Gecmis.Count == 0)
            return;

        DialogResult cevap = MessageBox.Show(this, "Sohbet geçmişi silinsin mi?", "Geçmişi temizle",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return;

        _chatServisi.GecmisiTemizle();
        GecmisiGoster();
        DurumYaz("Geçmiş temizlendi. Bot önceki mesajları artık hatırlamıyor.");
    }

    private async void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (_chatServisi.Gecmis.Count == 0)
        {
            DurumYaz("Kaydedilecek mesaj yok.", hata: true);
            return;
        }

        using var pencere = new SaveFileDialog { Filter = DosyaFiltresi, FileName = "sohbet.sohbet.json" };
        if (pencere.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            await _dosyaServisi.KaydetAsync(pencere.FileName, _chatServisi.Gecmis);
            DurumYaz("Sohbet kaydedildi.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            DurumYaz("Dosya kaydedilemedi: " + ex.Message, hata: true);
        }
    }

    private async void btnAc_Click(object? sender, EventArgs e)
    {
        using var pencere = new OpenFileDialog { Filter = DosyaFiltresi };
        if (pencere.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            _chatServisi.GecmisiYukle(await _dosyaServisi.OkuAsync(pencere.FileName));
            GecmisiGoster();
            DurumYaz($"{_chatServisi.Gecmis.Count} mesaj yüklendi.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ChatServisiException)
        {
            DurumYaz("Dosya açılamadı: " + ex.Message, hata: true);
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e) => _iptalKaynagi?.Cancel();

    /// <summary>Hata veya iptalde mesajı sohbetten çıkarıp yazı kutusuna geri koyar.</summary>
    private void GonderilemeyenMesajiGeriAl(string metin)
    {
        if (IsDisposed)
            return;
        GecmisiGoster();
        txtMesaj.Text = metin;
        txtMesaj.SelectionStart = metin.Length;
    }

    private void GecmisiGoster()
    {
        rtbSohbet.Clear();
        foreach (ChatMesaji mesaj in _chatServisi.Gecmis)
            MesajEkle(mesaj.Rol, mesaj.Icerik);
    }

    private void MesajEkle(string rol, string icerik)
    {
        if (IsDisposed)
            return;

        bool kullanici = rol == ChatMesaji.KullaniciRolu;
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionColor = kullanici ? Color.RoyalBlue : Color.SeaGreen;
        using (var kalin = new Font(rtbSohbet.Font, FontStyle.Bold))
        {
            rtbSohbet.SelectionFont = kalin;
            rtbSohbet.AppendText((kullanici ? "Siz" : "Bot") + Environment.NewLine);
        }

        rtbSohbet.SelectionColor = rtbSohbet.ForeColor;
        rtbSohbet.SelectionFont = rtbSohbet.Font;
        rtbSohbet.AppendText(icerik + Environment.NewLine + Environment.NewLine);
        rtbSohbet.ScrollToCaret();
    }

    /// <summary>İstek sürerken düğmeleri kilitler; böylece aynı anda iki istek gönderilemez.</summary>
    private void MesgulAyarla(bool mesgul, string? durum = null)
    {
        _iptalKaynagi?.Dispose();
        _iptalKaynagi = mesgul ? new CancellationTokenSource() : null;
        if (IsDisposed)
            return;

        btnGonder.Enabled = btnYenile.Enabled = btnTemizle.Enabled = !mesgul;
        btnKaydet.Enabled = btnAc.Enabled = cmbModel.Enabled = !mesgul;
        btnIptal.Enabled = mesgul;
        if (durum != null)
            DurumYaz(durum);
    }

    private void DurumYaz(string metin, bool hata = false)
    {
        if (IsDisposed)
            return;
        lblDurum.Text = metin;
        lblDurum.ForeColor = hata ? Color.Firebrick : SystemColors.ControlText;
    }
}
