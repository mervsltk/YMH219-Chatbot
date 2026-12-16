using System.Net;
using System.Text;
using System.Text.Json;
using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>Yerel Ollama sunucusuyla konuşur ve konuşma geçmişini tutar.</summary>
public class ChatServisi : IChatServisi
{
    private readonly HttpClient _http;
    private readonly List<ChatMesaji> _gecmis = new();

    public string Model { get; set; } = "";
    public string SistemTalimati { get; set; } = "";

    // Liste dışarıya salt okunur verilir; yalnızca bu sınıf değiştirebilir.
    public IReadOnlyList<ChatMesaji> Gecmis => _gecmis.AsReadOnly();

    public ChatServisi(string sunucuAdresi = "http://localhost:11434")
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(sunucuAdresi),
            // Model ilk mesajda belleğe yüklendiği için yanıt uzun sürebilir.
            Timeout = TimeSpan.FromMinutes(5)
        };
    }

    public async Task<string> MesajGonderAsync(string metin, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new ChatServisiException("Boş mesaj gönderilemez.");
        if (string.IsNullOrWhiteSpace(Model))
            throw new ChatServisiException("Önce bir model seçin.");

        var kullaniciMesaji = new ChatMesaji(ChatMesaji.KullaniciRolu, metin.Trim());
        var istek = new SohbetIstegi
        {
            Model = Model,
            Mesajlar = IstekMesajlariniHazirla(kullaniciMesaji),
            Akis = false
        };

        string json = JsonSerializer.Serialize(istek);
        using var govde = new StringContent(json, Encoding.UTF8, "application/json");

        string yanitJson = await IstekGonderAsync(() => _http.PostAsync("/api/chat", govde, iptal), iptal);
        string? yanit = Coz<SohbetYaniti>(yanitJson).Mesaj?.Icerik;

        if (string.IsNullOrWhiteSpace(yanit))
            throw new ChatServisiException("Model boş bir yanıt döndürdü. Tekrar deneyin.");

        // Geçmişe ancak istek başarılı olunca eklenir; böylece hatalı denemeler bağlamı bozmaz.
        _gecmis.Add(kullaniciMesaji);
        _gecmis.Add(new ChatMesaji(ChatMesaji.BotRolu, yanit.Trim()));
        return yanit.Trim();
    }

    public async Task<List<string>> ModelleriGetirAsync(CancellationToken iptal = default)
    {
        string json = await IstekGonderAsync(() => _http.GetAsync("/api/tags", iptal), iptal);
        var modeller = Coz<ModelListesiYaniti>(json).Modeller ?? new List<ModelBilgisi>();
        return modeller.Select(m => m.Ad).OrderBy(ad => ad).ToList();
    }

    public void GecmisiTemizle() => _gecmis.Clear();

    public void GecmisiYukle(IEnumerable<ChatMesaji> mesajlar)
    {
        var yeniGecmis = mesajlar.ToList();
        _gecmis.Clear();
        _gecmis.AddRange(yeniGecmis);
    }

    /// <summary>
    /// Model önceki mesajları kendisi hatırlamaz. Bağlamın korunması için her istekte
    /// sistem talimatı + tüm geçmiş + yeni mesaj birlikte gönderilir.
    /// </summary>
    private List<ChatMesaji> IstekMesajlariniHazirla(ChatMesaji yeniMesaj)
    {
        var mesajlar = new List<ChatMesaji>();
        if (!string.IsNullOrWhiteSpace(SistemTalimati))
            mesajlar.Add(new ChatMesaji(ChatMesaji.SistemRolu, SistemTalimati.Trim()));

        mesajlar.AddRange(_gecmis);
        mesajlar.Add(yeniMesaj);
        return mesajlar;
    }

    /// <summary>İsteği gönderir; ağ ve HTTP hatalarını anlaşılır mesajlara çevirir.</summary>
    private async Task<string> IstekGonderAsync(Func<Task<HttpResponseMessage>> istek, CancellationToken iptal)
    {
        try
        {
            using HttpResponseMessage yanit = await istek();
            string icerik = await yanit.Content.ReadAsStringAsync(iptal);

            if (yanit.StatusCode == HttpStatusCode.NotFound)
                throw new ChatServisiException(
                    $"\"{Model}\" modeli bulunamadı. Komut satırında \"ollama pull {Model}\" ile indirebilirsiniz.");
            if (!yanit.IsSuccessStatusCode)
                throw new ChatServisiException($"Ollama bir hata döndürdü (HTTP {(int)yanit.StatusCode}).");

            return icerik;
        }
        catch (HttpRequestException ex)
        {
            throw new ChatServisiException(
                "Ollama'ya ulaşılamadı. Ollama'nın kurulu ve çalışır durumda olduğunu kontrol edin.", ex);
        }
        // Kullanıcının iptali burada yakalanmaz; yalnızca zaman aşımı hataya çevrilir.
        catch (OperationCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new ChatServisiException("Model zamanında yanıt vermedi. Daha küçük bir model deneyin.", ex);
        }
    }

    private static T Coz<T>(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json)
                   ?? throw new ChatServisiException("Ollama'dan boş yanıt geldi.");
        }
        catch (JsonException ex)
        {
            throw new ChatServisiException("Ollama'dan gelen yanıt çözümlenemedi.", ex);
        }
    }
}
