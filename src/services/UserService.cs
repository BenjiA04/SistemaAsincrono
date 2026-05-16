
interface IUserService
{
    Task GetUserAsync(int num); 
}

class UserService: IUserService
{
    private readonly IJsonService _ijsonService;
    
    public UserService(IJsonService i)
    {
        _ijsonService = i;
    }

    public async Task GetUserAsync(int num)
    {
        HttpClient cliente = new HttpClient();

        try
        {
            var llamada = cliente.GetAsync($"https://randomuser.me/api/?results={num}");
            Console.Write("\nRecibiendo respuesta");

            while (!llamada.IsCompleted)
            {
                for(int i=0; i<4; i++)
                {
                    Console.Write(".");
                    await Task.Delay(3000); // 3 segundos
                }
            }

            var respuestaHttp = await llamada;
            var datos = await respuestaHttp.Content.ReadAsStringAsync();

            await _ijsonService.GetJsonAsync(datos); // Metodo que convierte el json en un objeto Usuario
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Servicio no encontrado: {ex.Message}");
        }
        catch (TaskCanceledException ex)
        {
            Console.WriteLine($"La solicitud llevo demasiado tiempo: {ex.Message}");
        }        
    }
}