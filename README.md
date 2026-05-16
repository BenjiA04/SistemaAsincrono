# PROGRAMA ASINCRONICO

## Descripción

Este proyecto consiste en una aplicación de consola desarrollada en C# que muestra una serie de usuarios generados mediante la API pública "Random User Generator". 
El programa está enfocado en el uso de programación asíncrona utilizando `async` y `await`, permitiendo realizar las conexiones HTTP y el procesamiento de datos de 
manera no bloqueante.

Además, el proyecto implementa dos principios SOLID:

- **Principio de Responsabilidad Única (SRP):**  
  Cada clase tiene una única responsabilidad dentro del sistema.

- **Principio de Inversión de Dependencias (DIP):**  
  Las clases dependen de interfaces en lugar de implementaciones concretas, reduciendo el acoplamiento y mejorando la flexibilidad del código.

---

# Estructura del Proyecto

## Program.cs
Contiene el método `Main` y se encarga de inicializar las dependencias principales del programa.

---

## UI

### Menu.cs
Contiene la interacción con el usuario y permite indicar la cantidad de usuarios que se desean generar.

---

## Models

### Usuario.cs
Contiene las estructuras y propiedades necesarias para almacenar los datos obtenidos desde el JSON de la API.

---

## Services

### UserService.cs
Se encarga de realizar la conexión HTTP y obtener la información desde la API.

### JsonService.cs
Procesa la información recibida y la convierte desde JSON a objetos utilizables en el programa.

### MessageService.cs
Muestra la información del usuario en consola con un formato más organizado.
