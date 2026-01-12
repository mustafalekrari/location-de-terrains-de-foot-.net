# Guide de Configuration

## Variables d'Environnement

### Développement

Créez un fichier `.env` à la racine du projet:

```env
ASPNETCORE_ENVIRONMENT=Development
DB_SERVER=localhost
DB_NAME=TerrainDB
DB_USER=sa
DB_PASSWORD=YourPassword123!
```

### Production

```env
ASPNETCORE_ENVIRONMENT=Production
DB_SERVER=your-production-server
DB_NAME=TerrainDB
DB_USER=sa
DB_PASSWORD=your-secure-password
ASPNETCORE_URLS=https://yourdomain.com
```

## Configuration de la Base de Données

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TerrainDB;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

### Chaînes de Connexion Alternatives

#### SQL Server avec authentification
```
Server=YOUR_SERVER;Database=TerrainDB;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=true;
```

#### SQL Server Azure
```
Server=tcp:YOUR_SERVER.database.windows.net,1433;Initial Catalog=TerrainDB;Persist Security Info=False;User ID=YOUR_USER;Password=YOUR_PASSWORD;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

#### SQL Server avec Windows Authentication
```
Server=YOUR_SERVER;Database=TerrainDB;Trusted_Connection=true;
```

## Configuration de l'Authentification

### Paramètres de Mot de Passe

Dans `Program.cs`:

```csharp
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireDigit = true;
})
```

### Paramètres de Verrouillage

```csharp
options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
options.Lockout.MaxFailedAccessAttempts = 5;
options.Lockout.AllowedForNewUsers = true;
```

## Configuration de Session

### Durée de Session

Dans `Program.cs`:

```csharp
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
```

## Configuration HTTPS

### Certificat Auto-Signé (Développement)

```bash
dotnet dev-certs https --trust
```

### Certificat Production

1. Obtenez un certificat SSL/TLS
2. Configurez dans `appsettings.json`:

```json
{
  "Kestrel": {
    "Endpoints": {
      "Https": {
        "Url": "https://0.0.0.0:443",
        "Certificate": {
          "Path": "/path/to/certificate.pfx",
          "Password": "your-password"
        }
      }
    }
  }
}
```

## Configuration du Logging

### Niveaux de Log

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Fournisseurs de Log

```csharp
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.AddEventSourceLogger();
```

## Configuration Docker

### Variables d'Environnement

Dans `docker-compose.yml`:

```yaml
environment:
  - ASPNETCORE_ENVIRONMENT=Production
  - ConnectionStrings__DefaultConnection=Server=sqlserver;Database=TerrainDB;User Id=sa;Password=YourPassword123!;TrustServerCertificate=true;
```

### Volumes

```yaml
volumes:
  - ./appsettings.Production.json:/app/appsettings.Production.json
  - ./logs:/app/logs
```

## Configuration de Cors

Si vous avez besoin de CORS:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

app.UseCors("AllowAll");
```

## Configuration de Compression

```csharp
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

app.UseResponseCompression();
```

## Configuration de Cache

```csharp
builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();
```

## Configuration de Sécurité

### Headers de Sécurité

```csharp
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    await next();
});
```

### HSTS

```csharp
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}
```

## Configuration de la Base de Données

### Migrations Automatiques

```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}
```

### Seed de Données

```csharp
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    SeedData.Initialize(context);
}
```

## Configuration de Performance

### Lazy Loading

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseLazyLoadingProxies()
           .UseSqlServer(connectionString));
```

### Query Tracking

```csharp
var terrains = _context.Terrains.AsNoTracking().ToList();
```

## Configuration de Monitoring

### Application Insights

```csharp
builder.Services.AddApplicationInsightsTelemetry();
```

### Health Checks

```csharp
builder.Services.AddHealthChecks()
    .AddSqlServer(connectionString);

app.MapHealthChecks("/health");
```

## Checklist de Configuration

- [ ] Chaîne de connexion configurée
- [ ] Variables d'environnement définies
- [ ] Certificat HTTPS configuré
- [ ] Logging configuré
- [ ] Session configurée
- [ ] Authentification configurée
- [ ] CORS configuré (si nécessaire)
- [ ] Compression activée
- [ ] Headers de sécurité configurés
- [ ] Migrations appliquées
- [ ] Données de seed chargées
