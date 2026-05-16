

class Program
{
    static async Task Main()
    {
        Console.WriteLine("\nIniciando programa...");
        
        IMensageService mensage = new MensageService();
        IJsonService json = new JsonService(mensage);
        IUserService user = new UserService(json);
        Menu menu = new Menu(user);
        
        await menu.ShowMenuAsync();
    }
}