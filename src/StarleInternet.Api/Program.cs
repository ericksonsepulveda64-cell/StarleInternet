
using System.Data;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using StarleInternet.Api.Data;
using StarleInternet.Api.Models;
using StarleInternet.Api.Servicios;

var builder = WebApplication.CreateBuilder(args);

// ======================================
// SERVICIOS
// ======================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Introduce el token JWT para autorizar las solicitudes.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

builder.Services.AddDbContext<StarleDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddScoped<ValidadorReactivacionServicio>();

// ======================================
// CONFIGURACIÃ“N JWT
// ======================================

var secretKey = builder.Configuration["Jwt:SecretKey"];
var issuer = builder.Configuration["Jwt:Issuer"] ?? "StarleInternet";
var audience = builder.Configuration["Jwt:Audience"] ?? "StarleInternet";

if (string.IsNullOrWhiteSpace(secretKey) || secretKey.Length < 32)
{
    throw new InvalidOperationException(
        "La clave JWT no estÃ¡ configurada correctamente.");
}

var signingKey = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(secretKey));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// ======================================
// CONFIGURACIÃ“N GENERAL
// ======================================

app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// ======================================
// AUTENTICACIÃ“N Y PROPIETARIO
// ======================================

app.MapGet("/auth/estado-inicial", async (StarleDbContext db) =>
{
    var existeUsuario = await db.Usuarios.AnyAsync();

    return Results.Ok(new
    {
        requiereRegistro = !existeUsuario
    });
});

// ======================================
// REGISTRO ÃšNICO DEL PROPIETARIO
// ======================================

app.MapPost("/auth/registro-propietario", async (
    RegistroPropietarioRequest datos,
    StarleDbContext db,
    IPasswordHasher<Usuario> passwordHasher) =>
{
    if (string.IsNullOrWhiteSpace(datos.Nombre) ||
        string.IsNullOrWhiteSpace(datos.Apellido) ||
        string.IsNullOrWhiteSpace(datos.Usuario) ||
        string.IsNullOrWhiteSpace(datos.Contrasena))
    {
        return Results.BadRequest(new
        {
            mensaje = "Todos los campos son obligatorios."
        });
    }

    if (datos.Contrasena.Length < 8)
    {
        return Results.BadRequest(new
        {
            mensaje = "La contraseÃ±a debe tener al menos 8 caracteres."
        });
    }

    await using var transaction =
        await db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable);

    if (await db.Usuarios.AnyAsync())
    {
        return Results.Conflict(new
        {
            mensaje = "El propietario ya fue registrado. El registro inicial estÃ¡ cerrado."
        });
    }

    var usuario = new Usuario
    {
        Nombre = datos.Nombre.Trim(),
        Apellido = datos.Apellido.Trim(),
        NombreUsuario = datos.Usuario.Trim(),
        Rol = "Propietario",
        Estado = true,
        FechaRegistro = DateOnly.FromDateTime(DateTime.Today)
    };

    usuario.Contrasena = passwordHasher.HashPassword(
        usuario,
        datos.Contrasena);

    db.Usuarios.Add(usuario);

    try
    {
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
    catch (DbUpdateException)
    {
        return Results.Conflict(new
        {
            mensaje = "No se pudo crear la cuenta. Comprueba que el nombre de usuario no estÃ© repetido."
        });
    }

    return Results.Created("/auth/estado-inicial", new
    {
        mensaje = "Propietario registrado correctamente. Ya puedes iniciar sesiÃ³n.",
        usuario = usuario.NombreUsuario
    });
});

// ======================================
// INICIAR SESIÃ“N
// ======================================

app.MapPost("/auth/login", async (
    LoginRequest datos,
    StarleDbContext db,
    IPasswordHasher<Usuario> passwordHasher) =>
{
    if (string.IsNullOrWhiteSpace(datos.Usuario) ||
        string.IsNullOrWhiteSpace(datos.Contrasena))
    {
        return Results.BadRequest(new
        {
            mensaje = "Debes introducir el usuario y la contraseÃ±a."
        });
    }

    var usuario = await db.Usuarios.FirstOrDefaultAsync(
        u => u.NombreUsuario == datos.Usuario.Trim());

    if (usuario == null || !usuario.Estado)
    {
        return Results.Unauthorized();
    }

    var resultado = passwordHasher.VerifyHashedPassword(
        usuario,
        usuario.Contrasena,
        datos.Contrasena);

    if (resultado == PasswordVerificationResult.Failed)
    {
        return Results.Unauthorized();
    }

    var claims = new[]
    {
        new Claim(
            ClaimTypes.NameIdentifier,
            usuario.UsuarioID.ToString()),

        new Claim(
            ClaimTypes.Name,
            usuario.NombreUsuario),

        new Claim(
            ClaimTypes.Role,
            usuario.Rol)
    };

    var credentials = new SigningCredentials(
        signingKey,
        SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: issuer,
        audience: audience,
        claims: claims,
        expires: DateTime.UtcNow.AddHours(8),
        signingCredentials: credentials);

    var tokenTexto = new JwtSecurityTokenHandler()
        .WriteToken(token);

    return Results.Ok(new
    {
        mensaje = "Inicio de sesiÃ³n correcto.",
        token = tokenTexto,
        usuario = new
        {
            usuario.UsuarioID,
            usuario.Nombre,
            usuario.Apellido,
            usuario.NombreUsuario,
            usuario.Rol
        }
    });
});

// ======================================
// RESTABLECER CONTRASEÃ‘A
// TEMPORAL - SOLO DESARROLLO
// ======================================

if (app.Environment.IsDevelopment())
{
    app.MapPost("/auth/restablecer-contrasena", async (
        RestablecerContrasenaRequest datos,
        StarleDbContext db,
        IPasswordHasher<Usuario> passwordHasher) =>
    {
        if (string.IsNullOrWhiteSpace(datos.Usuario) ||
            string.IsNullOrWhiteSpace(datos.NuevaContrasena))
        {
            return Results.BadRequest(new
            {
                mensaje = "Debes introducir el usuario y la nueva contraseÃ±a."
            });
        }

        if (datos.NuevaContrasena.Length < 8)
        {
            return Results.BadRequest(new
            {
                mensaje = "La contraseÃ±a debe tener al menos 8 caracteres."
            });
        }

        if (!string.Equals(
            datos.Usuario.Trim(),
            "Esepulveda",
            StringComparison.OrdinalIgnoreCase))
        {
            return Results.NotFound(new
            {
                mensaje = "Usuario no encontrado."
            });
        }

        var usuario = await db.Usuarios.FirstOrDefaultAsync(
            u => u.NombreUsuario == "Esepulveda");

        if (usuario == null)
        {
            return Results.NotFound(new
            {
                mensaje = "No se encontrÃ³ el propietario."
            });
        }

        usuario.Contrasena = passwordHasher.HashPassword(
            usuario,
            datos.NuevaContrasena);

        await db.SaveChangesAsync();

        return Results.Ok(new
        {
            mensaje = "ContraseÃ±a restablecida correctamente.",
            usuario = usuario.NombreUsuario
        });
    });
}

// ======================================
// CLIENTES
// TODOS LOS ENDPOINTS PROTEGIDOS CON JWT
// ======================================

app.MapGet("/clientes", async (StarleDbContext db) =>
{
    var clientes = await db.Clientes.ToListAsync();

    return Results.Ok(clientes);
}).RequireAuthorization();

app.MapGet("/clientes/{id}", async (
    int id,
    StarleDbContext db) =>
{
    var cliente = await db.Clientes.FindAsync(id);

    if (cliente == null)
        return Results.NotFound();

    return Results.Ok(cliente);
}).RequireAuthorization();

app.MapPost("/clientes", async (
    Cliente cliente,
    StarleDbContext db) =>
{
    db.Clientes.Add(cliente);

    await db.SaveChangesAsync();

    return Results.Created(
        $"/clientes/{cliente.ClienteID}",
        cliente);
}).RequireAuthorization();

app.MapPut("/clientes/{id}", async (
    int id,
    Cliente clienteActualizado,
    StarleDbContext db) =>
{
    var cliente = await db.Clientes.FindAsync(id);

    if (cliente == null)
        return Results.NotFound();

    cliente.Nombre = clienteActualizado.Nombre;
    cliente.Apellido = clienteActualizado.Apellido;
    cliente.Cedula = clienteActualizado.Cedula;
    cliente.Telefono = clienteActualizado.Telefono;
    cliente.Correo = clienteActualizado.Correo;
    cliente.Direccion = clienteActualizado.Direccion;
    cliente.FechaRegistro = clienteActualizado.FechaRegistro;
    cliente.Estado = clienteActualizado.Estado;

    await db.SaveChangesAsync();

    return Results.Ok(cliente);
}).RequireAuthorization();

app.MapDelete("/clientes/{id}", async (
    int id,
    StarleDbContext db) =>
{
    var cliente = await db.Clientes.FindAsync(id);

    if (cliente == null)
        return Results.NotFound();

    db.Clientes.Remove(cliente);

    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        mensaje = "Cliente eliminado correctamente",
        clienteID = id
    });
}).RequireAuthorization();

// ======================================
// SERVICIOS - PATRÃ“N STATE
// TODOS LOS ENDPOINTS PROTEGIDOS CON JWT
// ======================================

// Consultar un servicio
app.MapGet("/servicios/{id}", async (
    int id,
    StarleDbContext db) =>
{
    var servicio = await db.Servicios.FindAsync(id);

    if (servicio == null)
        return Results.NotFound(new { mensaje = "Servicio no encontrado." });

    return Results.Ok(servicio);
}).RequireAuthorization();

// Suspender por falta de pago
app.MapPost("/servicios/{id}/suspender", async (
    int id,
    StarleDbContext db) =>
{
    var servicio = await db.Servicios.FindAsync(id);

    if (servicio == null)
        return Results.NotFound(new { mensaje = "Servicio no encontrado." });

    var estado = new StarleInternet.Api.EstadosServicio.ServicioInternet(
        servicio.Estado);

    try
    {
        estado.SuspenderPorFaltaDePago();
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }

    servicio.Estado = estado.EstadoActual;
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        mensaje = "Servicio suspendido correctamente.",
        servicioID = id,
        estado = servicio.Estado
    });
}).RequireAuthorization();

// Reactivar despuÃ©s de comprobar el pago del perÃ­odo correspondiente
app.MapPost("/servicios/{id}/reactivar", async (
    int id,
    StarleDbContext db,
    ValidadorReactivacionServicio validador) =>
{
    var servicio = await db.Servicios.FindAsync(id);

    if (servicio == null)
        return Results.NotFound(new { mensaje = "Servicio no encontrado." });

    var estado = new StarleInternet.Api.EstadosServicio.ServicioInternet(
        servicio.Estado);

    try
    {
        estado.ReactivarPorPago();
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }

    var pagos = await db.Pagos
        .Where(p =>
            p.ClienteID == servicio.ClienteID &&
            p.PlanID == servicio.PlanID)
        .ToListAsync();

    var validacion = validador.Validar(servicio, pagos);

    if (!validacion.EsValido)
    {
        return Results.BadRequest(new
        {
            mensaje = validacion.Mensaje
        });
    }

    servicio.Estado = estado.EstadoActual;
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        mensaje = "Servicio reactivado correctamente. El pago fue verificado.",
        servicioID = id,
        estado = servicio.Estado,
        periodoValidado = validacion.PeriodoRequerido
    });
}).RequireAuthorization();

// Activar servicio
app.MapPost("/servicios/{id}/activar", async (
    int id,
    StarleDbContext db) =>
{
    var servicio = await db.Servicios.FindAsync(id);

    if (servicio == null)
        return Results.NotFound(new { mensaje = "Servicio no encontrado." });

    var estado = new StarleInternet.Api.EstadosServicio.ServicioInternet(
        servicio.Estado);

    try
    {
        estado.Activar();
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }

    servicio.Estado = estado.EstadoActual;
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        mensaje = "Servicio activado correctamente.",
        servicioID = id,
        estado = servicio.Estado
    });
}).RequireAuthorization();

// Cancelar servicio
app.MapPost("/servicios/{id}/cancelar", async (
    int id,
    StarleDbContext db) =>
{
    var servicio = await db.Servicios.FindAsync(id);

    if (servicio == null)
        return Results.NotFound(new { mensaje = "Servicio no encontrado." });

    var estado = new StarleInternet.Api.EstadosServicio.ServicioInternet(
        servicio.Estado);

    try
    {
        estado.Cancelar();
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }

    servicio.Estado = estado.EstadoActual;
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        mensaje = "Servicio cancelado correctamente.",
        servicioID = id,
        estado = servicio.Estado
    });
}).RequireAuthorization();

// ======================================
// INICIAR APLICACIÃ“N
// ======================================

app.Run();

// ======================================
// MODELOS DE AUTENTICACIÃ“N
// ======================================

public record RegistroPropietarioRequest(
    string Nombre,
    string Apellido,
    string Usuario,
    string Contrasena);

public record LoginRequest(
    string Usuario,
    string Contrasena);

public record RestablecerContrasenaRequest(
    string Usuario,
    string NuevaContrasena);


