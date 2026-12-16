using System.Text.Encodings.Web;
using System.Text.Json;
using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>Sohbet geçmişini JSON dosyasına yazar ve dosyadan okur.</summary>
public class GecmisDosyaServisi
{
    private static readonly JsonSerializerOptions Ayarlar = new()
    {
        WriteIndented = true,
        // Türkçe karakterler dosyada ı gibi değil, okunur biçimde yazılsın.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public async Task KaydetAsync(string dosyaYolu, IReadOnlyList<ChatMesaji> gecmis)
    {
        string json = JsonSerializer.Serialize(gecmis, Ayarlar);
        await File.WriteAllTextAsync(dosyaYolu, json);
    }

    public async Task<List<ChatMesaji>> OkuAsync(string dosyaYolu)
    {
        string json = await File.ReadAllTextAsync(dosyaYolu);
        List<ChatMesaji>? mesajlar;
        try
        {
            mesajlar = JsonSerializer.Deserialize<List<ChatMesaji>>(json);
        }
        catch (JsonException ex)
        {
            throw new ChatServisiException("Dosya geçerli bir sohbet kaydı değil.", ex);
        }

        if (mesajlar is null || mesajlar.Any(m => !GecerliMi(m)))
            throw new ChatServisiException("Dosya geçerli bir sohbet kaydı değil.");
        return mesajlar;
    }

    private static bool GecerliMi(ChatMesaji? mesaj) =>
        mesaj is { Icerik: not null, Rol: ChatMesaji.KullaniciRolu or ChatMesaji.BotRolu };
}
