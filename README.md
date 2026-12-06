# MiPrimerAPI — Creación y Consumo de APIs con ASP.NET Core

**Asignatura:** Programación II (`2026-C-3-2723-2877-TDS-006`)  
**Institución:** Instituto Tecnológico de Las Américas (ITLA)  
**Estudiante:** Franklyn Enmanuel Santana Rodríguez (`2025-2089`)  
**Tecnologías:** ASP.NET Core 8 Web API · Entity Framework Core 8 · SQL Server · Swagger / OpenAPI · `HttpClient`

---

## Descripción

Proyecto práctico desarrollado en **ASP.NET Core 8 Web API** siguiendo una estructura limpia por responsabilidades (*Clean Code*):

1. **API RESTful propia (`ProductController`):** CRUD completo sobre productos conectado a **SQL Server** mediante **Entity Framework Core** (`Code First` con migración `InitialCreate`), usando patrón Repositorio (`IProductRepository` / `ProductRepository`), capa de Servicio (`ProductService`) y `DTOs`.
2. **Consumo de API externa (`ExternalController`):** Integración con `https://reqres.in/api/users` mediante `HttpClient` inyectado (`AddHttpClient<ExternalApiService>()`), incluyendo tanto la respuesta JSON original como la **deserialización tipada a `List<User>`** (Bonus del taller).

---

## Arquitectura del Proyecto

![Arquitectura RESTful Clean Code de MiPrimerAPI](docs/arquitectura_miprimerapi.png)

---

## Estructura de Carpetas (Clean Code)

```text
MiPrimerAPI/
├── Controllers/
│   ├── ProductController.cs      # Endpoints CRUD (/api/product)
│   └── ExternalController.cs     # Endpoints externos (/api/external/users y /raw)
├── DTOs/
│   └── ProductDto.cs             # ProductDto, CreateProductDto, UpdateProductDto
├── Models/
│   ├── Product.cs                # Entidad de BD (Id, Name, Price)
│   └── User.cs                   # Modelos User y UserResponse para deserialización
├── Repositories/
│   ├── IProductRepository.cs     # Contrato de acceso a datos
│   └── ProductRepository.cs      # Implementación asíncrona con EF Core
├── Services/
│   ├── ProductService.cs         # Reglas de negocio y mapeo de DTOs
│   └── ExternalApiService.cs     # Consumo de https://reqres.in/api/users
├── Data/
│   └── AppDbContext.cs           # Contexto EF Core, tabla Products y datos iniciales
├── Migrations/
│   └── *_InitialCreate.cs        # Migración inicial generada con EF Core
├── Program.cs                    # Configuración de DI, DbContext, HttpClient y Swagger
├── appsettings.json              # Cadena de conexión SQL Server (MiApiDb)
└── MiPrimerAPI.http              # Solicitudes listas para probar todos los endpoints
```

---

## Endpoints Implementados

### Parte 1 — API Propia de Productos (`/api/product`)

| Método | Ruta | Descripción | Respuesta |
|---|---|---|---|
| `GET` | `/api/product` | Lista todos los productos desde SQL Server | `200 OK` |
| `GET` | `/api/product/{id}` | Obtiene un producto por su ID | `200 OK` / `404 Not Found` |
| `POST` | `/api/product` | Crea un nuevo producto validando DTO | `201 Created` / `400 Bad Request` |
| `PUT` | `/api/product/{id}` | Actualiza un producto existente | `200 OK` / `404 Not Found` |
| `DELETE` | `/api/product/{id}` | Elimina un producto por ID | `204 No Content` / `404 Not Found` |

### Parte 2 — Consumo de API Externa (`/api/external`)

| Método | Ruta | Descripción | Respuesta |
|---|---|---|---|
| `GET` | `/api/external/users?page=1` | Consume `reqres.in` y devuelve `List<User>` deserializado | `200 OK` |
| `GET` | `/api/external/users/raw?page=1` | Consume `reqres.in` y devuelve el JSON original | `200 OK` |

---

## Cómo Ejecutar el Proyecto

1. **Verificar la cadena de conexión** en `appsettings.json` (configurada para SQL Server local `localhost`; si usas Visual Studio LocalDB, puedes cambiar `Server=localhost` por `Server=(localdb)\\mssqllocaldb`).
2. **Aplicar la migración y crear la base de datos `MiApiDb`:**
   ```powershell
   dotnet ef database update
   ```
   *(En la Consola del Administrador de Paquetes de Visual Studio: `Update-Database`)*
3. **Ejecutar la API:**
   ```powershell
   dotnet run
   ```
4. **Probar en Swagger UI o navegador:**
   - Swagger UI: `http://localhost:5000/swagger`
   - Productos propios: `GET http://localhost:5000/api/product`
   - Usuarios externos (deserializados): `GET http://localhost:5000/api/external/users`
   - Usuarios externos (JSON original): `GET http://localhost:5000/api/external/users/raw`

---

## Evidencia de Ejecución y Pruebas en Vivo

![Evidencia de migración SQL Server y pruebas HTTP en vivo](docs/evidencia_pruebas_api.png)
