interface IMensageService
{
    Task ShowMensageAsync(UsuariosApi respuesta);
}

class MensageService : IMensageService
{
    public async Task ShowMensageAsync(UsuariosApi respuesta)
    {
        int cont = 0;
        foreach(Usuario i in respuesta.results)
        {
            await Task.Delay(2000);
            Console.WriteLine("===============");
            Console.WriteLine($"-Usuario #{cont+=1}-");
            Console.WriteLine($"Nombre Completo: {i.name.title}. {i.name.first} {i.name.last}");
            Console.WriteLine($"Genero: {i.gender}");
            Console.WriteLine($"Email: {i.email}");
            Console.WriteLine($"Pais: {i.location.country}, {i.location.state}, {i.location.city} ");
            Console.WriteLine("===============\n"); 
        }
    }
}