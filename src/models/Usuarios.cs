
class UsuariosApi
{
    public required List<Usuario> results { get; set; }
}

class Usuario
{
    public required Nombre name {get; set;}
    public required string gender {get; set;}
    public required string email {get; set;}
    public required Localizacion location {get; set;}
}

class Nombre
{
    public required string title {get; set;}
    public required string first {get; set;}
    public required string last {get; set;}
}

class Localizacion
{
    public required string city {get; set;}
    public required string state {get; set;}
    public required string country {get; set;}
}