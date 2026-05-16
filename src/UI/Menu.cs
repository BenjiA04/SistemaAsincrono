class Menu
{
    private readonly IUserService _userService;

    public Menu(IUserService u)
    {
        _userService = u;
    }

    public async Task ShowMenuAsync()
    {
        int cantidadUsuario;
        bool repetirPregunta = false;
        string volverBuscar;
        
        do {
            do
            {
                try
                {
                    Console.Write("\n¿Cuantos usuarios quieres generar? ");
                    cantidadUsuario = int.Parse(Console.ReadLine()!);

                    repetirPregunta = true;

                    await _userService.GetUserAsync(cantidadUsuario);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Formato Incorrecto.");
                    Console.WriteLine("Intentelo nuevamente.\n");
                }
            }while(repetirPregunta == false);

            Console.Write("¿Quieres buscar mas usuarios? ");
            volverBuscar = Console.ReadLine()!.ToUpper();

        }while(volverBuscar == "SI");
    }
}