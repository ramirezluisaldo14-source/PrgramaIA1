# UserRoles

Aplicación ASP.NET Core MVC .NET 10 con Identity, roles, tickets y API JWT.

## SQL Server
Actualiza `ConnectionStrings:Default` en `appsettings.json` o usa `dotnet user-secrets`/variables de entorno. Sustituye `Jwt:Key` por una clave aleatoria de al menos 32 caracteres fuera del control de versiones.

## Migraciones
Desde `UserRoles/UserRoles`:
```powershell
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```
La aplicación ejecuta `Database.MigrateAsync()` al iniciar.

Usuario inicial de desarrollo: `admin@codehub.com` / `Admin@123456`. Cámbialo inmediatamente en entornos reales.

Rutas principales: `/Account/Login`, `/Account/Register`, `/Home/Index`, `/Ticket/Index`, `/Ticket/MyTickets`, `/TicketStatus/Index`, `/PriorityTicket/Index`.
API: `POST /api/auth/login`, `GET/POST /api/tickets`, `GET /api/tickets/{id}`. Enviar `Authorization: Bearer <token>`.
