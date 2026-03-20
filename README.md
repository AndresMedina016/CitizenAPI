#CitizenAPI

API REST desarrollada en ASP.NET Core para gestionar ciudadanos en un sistema de registro civil

## ¿Cómo correr el proyecto?

1. Clonar el repositorio
2. Entrar en la carpeta del proyecto
3. Ejecutar: dotnet run
4. Abrir en el navegador: `http://localhost:5188/swagger`

## 12 Factor App

### 1. Codebase
El proyecto está versionado en Git con una rama principal `main`, una rama de integración `develop` y una rama de trabajo `P2-001`

### 2. Dependencies
Todas las dependencias estpan declaradas en `CitizenAPI.csproj` mediante paquetes de NuGet. No se requiere ninguna instalación manual

### 3. Config
La configuración está almacenada en `appsettings.json` y no en el código fuente:
- URL de la API externa: `ExternalApu:ObjectsUrl`
- Ruta del archivo CSV: `CsvFilePath`
- Configuración de logs: `Logging:LogLevel`

### 4. Backing Services
La API externa `https://api.restful-api.dev/objects` es tratada como un recurso adjunto. Su URL está en la configuración y puede cambiarse sin modificar el código

### 5. Build, Release, Run
- **Build:** `dotnet build`
- **Release:** `dotnet publish`
- **Run:** `dotnet run`

### 6. Processes
La aplicación es stateless. No guarda datos en memoria entre requests. Toda la persistencia se maneja en el archivo `citizens.csv`

### 7. Port Binding
La aplicación expone sus servicios a través del puerto `5188` definido en `Properties/launchSettings.json`

### 8. Concurrency
La aplicación puede escalar ejecutando múltiples instancias detrpas de un load balancer. Al ser stateless y usar un archivo como persistencia, múltiples procesos pueden atender reuqests simultáneamente

### 9. Disposability
La aplciación inicia en segundos con `dotnet run` y se detiene limpiamente con `Ctrl + C`

### 10. Dev / Prod Parity
Se mantiene paridad usando `appsettings.json` para desarrollo y `appsettings.Production.json` para producción. Ambos entornos usan el mismo código base

### 11. Logs
Los logs son tratados como streams de eventos usando el framework de logging de .NET:

info: Citizen created
info: Citizen updated
info: Citizen deleted
info: External API request executed
error: Error reading citizens file

### 12. Admin Processes
Las tareas administrativas como limpieza o migración de datos pueden ejecutarse como scripts separados sin afectar la aplicaciín principal
