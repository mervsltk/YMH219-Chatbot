using System.Text.Json.Serialization;

namespace Chatbot.Models;

/// <summary>Konuşmadaki tek bir mesaj. Ollama'nın beklediği role/content biçimindedir.</summary>
public class ChatMesaji
{
    public const string SistemRolu = "system";
    public const string KullaniciRolu = "user";
    public const string BotRolu = "assistant";

    [JsonPropertyName("role")]
    public string Rol { get; }

    [JsonPropertyName("content")]
    public string Icerik { get; }

    [JsonConstructor]
    public ChatMesaji(string rol, string icerik)
    {
        Rol = rol;
        Icerik = icerik;
    }
}
