using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// Arayüzün bildiği sohbet sözleşmesi. Form yalnızca bu arayüze bağlıdır;
/// ileride bulut tabanlı bir servis yazılırsa formu değiştirmek gerekmez.
/// </summary>
public interface IChatServisi
{
    string Model { get; set; }
    string SistemTalimati { get; set; }
    IReadOnlyList<ChatMesaji> Gecmis { get; }

    Task<string> MesajGonderAsync(string metin, CancellationToken iptal = default);
    Task<List<string>> ModelleriGetirAsync(CancellationToken iptal = default);
    void GecmisiTemizle();
    void GecmisiYukle(IEnumerable<ChatMesaji> mesajlar);
}
