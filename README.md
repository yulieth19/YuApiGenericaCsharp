# YuApiGenericaCsharp

Proyecto mínimo API compatible con SQL Server. Contiene solo los archivos necesarios para conectar y ejecutar consultas.

Pasos rápidos:

1. Edita `appsettings.json` y ajusta `ConnectionStrings:DefaultConnection` a tu servidor SQL Server.
2. En la carpeta del proyecto ejecuta:

```powershell
dotnet restore
dotnet run
```

3. Endpoints útiles:
- `GET /api/consultas/test` - prueba rápida
- `POST /api/consultas/consulta` - enviar SQL en el body (texto)
