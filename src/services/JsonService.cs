
using System.Text.Json;

interface IJsonService
{
    Task GetJsonAsync(string datos);
}

class JsonService : IJsonService
{
    private readonly IMensageService _mensageService;

    public JsonService(IMensageService m)
    {
        _mensageService = m;
    }

    public async Task GetJsonAsync(string datos)
    {
        try
        {
            Console.WriteLine("\n\nCargando Usuarios:\n");
            UsuariosApi respuesta = JsonSerializer.Deserialize<UsuariosApi>(datos)!; // Lo convierte en un objeto
            
            await Task.Delay(1000); // 1 segundo
            
            await _mensageService.ShowMensageAsync(respuesta); // Método que muestra los datos 
        }
        catch (Exception)
        {
            Console.WriteLine("Error al inicializar...");
        }
    }
}