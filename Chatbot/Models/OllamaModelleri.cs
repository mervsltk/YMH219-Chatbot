using System.Text.Json.Serialization;

namespace Chatbot.Models;

// Ollama API'sine gönderilen ve API'den gelen JSON gövdelerinin C# karşılıkları.

/// <summary>POST /api/chat isteğinin gövdesi.</summary>
public class SohbetIstegi
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = "";

    [JsonPropertyName("messages")]
    public List<ChatMesaji> Mesajlar { get; set; } = new();

    /// <summary>false: yanıt parça parça değil, tek seferde gelir.</summary>
    [JsonPropertyName("stream")]
    public bool Akis { get; set; }
}

/// <summary>POST /api/chat yanıtı.</summary>
public class SohbetYaniti
{
    [JsonPropertyName("message")]
    public ChatMesaji? Mesaj { get; set; }
}

/// <summary>GET /api/tags yanıtı: bilgisayarda kurulu modeller.</summary>
public class ModelListesiYaniti
{
    [JsonPropertyName("models")]
    public List<ModelBilgisi>? Modeller { get; set; }
}

public class ModelBilgisi
{
    [JsonPropertyName("name")]
    public string Ad { get; set; } = "";
}
