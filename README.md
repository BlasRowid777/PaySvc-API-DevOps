#  PaySvc API – Documentación Técnica y DevOps

![.NET](https://img.shields.io/badge/.NET_8.0-blue?logo=dotnet)
![Docker](https://img.shields.io/badge/Docker-Ready-blue?logo=docker)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Active-blue?logo=postgresql)
![Swagger](https://img.shields.io/badge/Swagger-UI-green?logo=swagger)
![CI/CD](https://img.shields.io/badge/CI%2FCD-Pipeline_Supported-success?logo=githubactions)
![License](https://img.shields.io/badge/License-MIT-green)

---

# Descripción General
**PaySvc API** es un sistema modular para la gestión y pago de servicios públicos (por ejemplo, ANDE, TIGO, etc.), diseñado como desafío técnico para un entorno **.NET 8 + DevOps**.  
La solución implementa autenticación JWT, idempotencia en pagos, persistencia con PostgreSQL y despliegue reproducible con Docker Compose.

---

# Stack Tecnológico
- **Lenguaje:** C# (.NET 8)
- **Framework:** ASP.NET Core Web API
- **ORM:** Entity Framework Core (Code-First)
- **Base de Datos:** PostgreSQL 16
- **Contenedores:** Docker + Docker Compose
- **Seguridad:** JWT Bearer Authentication
- **Documentación:** Swagger / OpenAPI
- **Logging:** Serilog + CorrelationId
- **CI/CD:** GitHub Actions o Jenkins Pipeline

---

# Arquitectura
```
┌──────────────────────────┐
│        Controllers        │  ← Endpoints REST (Auth, Services, Payments)
├──────────────────────────┤
│         Services          │  ← Lógica de negocio (AuthService, PaymentService)
├──────────────────────────┤
│          Data             │  ← EF Core + PayDbContext (PostgreSQL)
└──────────────────────────┘
```

Cada request incluye un **X-Correlation-Id** para trazabilidad y debugging distribuido.  
La seguridad se maneja mediante **JWT HS256**, con claves configuradas por variables de entorno.

---

# Ejecución con Docker Compose
```bash
docker compose up -d --build
```
> API disponible en: [http://localhost:8080/swagger](http://localhost:8080/swagger)

**Servicios desplegados:**
- API REST (`paysvc-pg-api`)
- PostgreSQL (`paysvc-pg-db`)

---

# Autenticación
| Acción | Método | Endpoint | Descripción |
|--------|---------|-----------|--------------|
| Registro | POST | `/auth/register` | Crea usuario nuevo |
| Login | POST | `/auth/login` | Devuelve token JWT |

Ejemplo de Login:
```json
{
  "email": "demo@demo.com",
  "password": "Passw0rd!"
}
```
**Respuesta:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

---

#  Consulta de Servicios
**Endpoint:** `GET /services?query=ande`
```json
[
  {
    "id": 1,
    "name": "ANDE",
    "category": "public"
  }
]
```

---

#  Pago de Servicios e Idempotencia
**Endpoint:** `POST /payments`

Header obligatorio:
```
Authorization: Bearer <token>
Idempotency-Key: 11111111-2222-3333-4444-555555555555
Content-Type: application/json
```

Body:
```json
{
  "providerId": 1,
  "reference": "1234567890",
  "totalDebtAmount": 120000,
  "amountToPay": 80000,
  "metadata": { "channel": "mobile" }
}
```

**Respuesta:**
```json
{
  "paymentId": "1366782b-fb2f-4f7b-834e-868a5c4e11a9",
  "status": "succeeded",
  "receipt": {
    "providerId": 1,
    "reference": "1234567890",
    "amount": 80000,
    "currency": "PYG",
    "paidAt": "2025-11-06T14:28:54.622709+00:00"
  }
}
```

**  Idempotencia comprobada:**
Reenviar la misma `Idempotency-Key` devuelve el mismo `paymentId` sin duplicar transacción.

---

#  Reportes
| Endpoint | Descripción |
|-----------|--------------|
| `GET /payments` | Listado de pagos por rango de fechas |
| `GET /payments/by-service/{providerId}` | Pagos agrupados por servicio |

Ejemplo:
```
GET /payments?from=2025-10-01T00:00:00Z&to=2025-12-31T23:59:59Z
```

---

#  Ejemplo de Respuesta Exitosa
| Campo | Descripción |
|--------|--------------|
| `paymentId` | Identificador único del pago |
| `status` | Estado del pago (`succeeded`) |
| `providerId` | ID del proveedor (ej: 1 - ANDE) |
| `reference` | Referencia del servicio |
| `amount` | Monto abonado en PYG |

---

## 🚀 DevOps y Despliegue
- Dockerfile multi-stage (`sdk` y `runtime`).
- Variables de entorno configuradas en `docker-compose.yml`.
- Integración lista para pipelines CI/CD (GitLab, Jenkins, GitHub Actions).
- Logging estructurado con Serilog y `X-Correlation-Id`.
- Listo para orquestación en Kubernetes con `Deployment`, `ConfigMap` y `Secret`.

---

#  Ejemplo de Pipeline CI/CD (GitHub Actions)
```yaml
name: CI/CD Pipeline

on:
  push:
    branches: [ main ]

jobs:
  build:
    runs-on: ubuntu-latest

    steps:
    - name: Checkout repository
      uses: actions/checkout@v4

    - name: Setup .NET 8
      uses: actions/setup-dotnet@v4
      with:
        dotnet-version: 8.0.x

    - name: Restore dependencies
      run: dotnet restore ./PaySvc.Api/PaySvc.Api.csproj

    - name: Build project
      run: dotnet build --configuration Release --no-restore

    - name: Run tests
      run: dotnet test --no-build --verbosity normal

    - name: Publish artifact
      run: dotnet publish ./PaySvc.Api/PaySvc.Api.csproj -c Release -o ./publish

  docker:
    runs-on: ubuntu-latest
    needs: build
    steps:
    - name: Checkout repository
      uses: actions/checkout@v4

    - name: Build Docker image
      run: docker build -t paysvc-api:latest .

    - name: Push to Docker Hub
      run: |
        echo "${{ secrets.DOCKERHUB_TOKEN }}" | docker login -u ${{ secrets.DOCKERHUB_USER }} --password-stdin
        docker tag paysvc-api ${{ secrets.DOCKERHUB_USER }}/paysvc-api:latest
        docker push ${{ secrets.DOCKERHUB_USER }}/paysvc-api:latest
```

---

El proyecto **PaySvc API** Implementa un flujo completo de autenticación, consulta y pago con idempotencia, totalmente automatizado con Docker Compose.  


