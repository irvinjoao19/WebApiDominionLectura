# WebApiDominionLectura

API REST para la gestión de lecturas de medidores — Dominion.  
Framework: ASP.NET Web API sobre **.NET Framework 4.8** · IIS.

## Requisitos

- Visual Studio 2019 o superior
- .NET Framework 4.8 SDK
- SQL Server accesible (ver cadena de conexión)

## Configuración inicial

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/irvinjoao19/WebApiDominionLectura.git
   cd WebApiDominionLectura/WebApiDominionLectura
   ```

2. Crear el archivo de cadena de conexión a partir del ejemplo:
   ```bash
   copy connectionStrings.example.config connectionStrings.config
   ```
   Editar `connectionStrings.config` con los datos reales del servidor SQL.

3. Restaurar paquetes NuGet:  
   Abrir `WebApiDominionLectura.sln` en Visual Studio → clic derecho en la solución → **Restore NuGet Packages**.

## Compilar

Abrir `WebApiDominionLectura/WebApiDominionLectura.sln` en Visual Studio y compilar con **Build → Build Solution** (`Ctrl+Shift+B`).

## Publicar en IIS

1. Clic derecho en el proyecto `WebApiDominionLectura` → **Publish**.
2. Seleccionar perfil de publicación (Web Deploy o carpeta).
3. Asegurarse de que `connectionStrings.config` exista en el servidor (no se publica desde el repo).

## Estructura del proyecto

```
WebApiDominionLectura/
├── WebApiDominionLectura/   # Proyecto principal (API)
│   ├── Controllers/         # Controladores Web API
│   ├── App_Start/           # Configuración de rutas y Web API
│   ├── connectionStrings.example.config  # Plantilla de conexión
│   └── Web.config
├── Negocio/                 # Capa de acceso a datos (ADO.NET + SPs)
└── Entidades/               # Modelos / entidades
```

## Notas

- `connectionStrings.config` está en `.gitignore`; nunca se commitea.
- Las imágenes subidas se guardan en `Imagen/` (ruta configurable en `Web.config` → `uploadFile`).
