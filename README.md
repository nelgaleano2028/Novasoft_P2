# WSR

Este proyecto es una aplicación web desarrollada con ASP.NET Core, que incluye funcionalidades de cuenta de usuario como login, creación de cuentas y gestión de cuentas.

## Requisitos Previos

- SDK de .NET 10.0 o superior instalado en tu sistema.
- Un editor de código como Visual Studio Code o Visual Studio.

## Instalación

1. Clona o descarga el repositorio del proyecto en tu máquina local.

2. Navega al directorio del proyecto:
   ```
   cd WSR
   ```

3. Restaura las dependencias del proyecto:
   ```
   dotnet restore
   ```

4. Construye el proyecto para asegurarte de que todo esté configurado correctamente:
   ```
   dotnet build
   ```

## Inicialización

1. Ejecuta la aplicación:
   ```
   dotnet run
   ```

2. Una vez que la aplicación esté ejecutándose, abre tu navegador web y ve a una de las siguientes URLs:
   - Para HTTPS: `https://localhost:7204`
   - Para HTTP: `http://localhost:5000`

   La aplicación debería cargar la página de inicio.

## Estructura del Proyecto

- **Controllers/**: Contiene los controladores de la aplicación (AccountController, HomeController).
- **Models/**: Define los modelos de datos (AccountModel, LoginModel, etc.).
- **Views/**: Contiene las vistas Razor para la interfaz de usuario.
- **wwwroot/**: Archivos estáticos como CSS, JavaScript y bibliotecas (Bootstrap, jQuery).
- **appsettings.json**: Configuración de la aplicación.

## Notas Adicionales

- Asegúrate de que los puertos 5000 y 7204 estén disponibles en tu sistema.
- Si encuentras problemas, verifica que el SDK de .NET esté instalado correctamente ejecutando `dotnet --version` en la terminal.