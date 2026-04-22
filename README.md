# 🔗 URL Shortener — AWS Lambda + RDS + .NET 8

Encurtador de URLs serverless construído com .NET 8 Minimal API, deployado no AWS Lambda com banco de dados PostgreSQL no Amazon RDS.

---

## 🏗️ Arquitetura

```
Cliente (Postman / Browser)
          │
          ▼
  AWS Lambda Function URL
          │
          ▼
  .NET 8 Minimal API (Lambda)
          │
          ▼
  Amazon RDS (PostgreSQL 17)
```

---

## ✨ Endpoints

| Método | Rota | Descrição |
|--------|------|-----------|
| `POST` | `/shorten?longUrl={url}` | Encurta uma URL e retorna a versão curta |
| `GET` | `/{code}` | Redireciona para a URL original (302) |

### Exemplo

```bash
# Encurtar
curl -X POST "https://<function-url>/shorten?longUrl=https://google.com"
# Retorna: "https://<function-url>/31b9535"

# Redirecionar
curl -L "https://<function-url>/31b9535"
# Redireciona para: https://google.com
```

---

## 🛠️ Stack

| Tecnologia | Uso |
|------------|-----|
| .NET 8 Minimal API | Framework da aplicação |
| AWS Lambda | Compute serverless |
| Amazon RDS PostgreSQL 17 | Banco de dados |
| Entity Framework Core 8 | ORM |
| Npgsql | Driver PostgreSQL |
| Amazon.Lambda.AspNetCoreServer.Hosting | Integração Lambda + ASP.NET |
| Swashbuckle | Swagger UI |

---

## 📁 Estrutura

```
url-shortener/
├── README.md
├── PROJETO.md
├── docker-compose.yml          # PostgreSQL local para desenvolvimento
└── src/
    └── UrlShortener/
        ├── Program.cs
        ├── aws-lambda-tools-defaults.json
        ├── appsettings.json
        ├── Data/
        │   └── AppDbContext.cs
        └── Models/
            └── ShortenedUrl.cs
```

---

## ☁️ Infraestrutura AWS

| Recurso | Detalhe |
|---------|---------|
| **Lambda** | Runtime dotnet8, 256MB, timeout 5s |
| **RDS** | PostgreSQL 17, db.t4g.micro, free tier |
| **VPC** | Lambda e RDS na mesma VPC |
| **Security Groups** | Lambda SG com acesso à porta 5432 do RDS SG |
| **IAM Role** | `AWSLambdaBasicExecutionRole` + `AWSLambdaVPCAccessExecutionRole` |
| **Região** | `us-east-1` |

---

## 🚀 Como rodar localmente

**Pré-requisitos:** .NET 8 SDK, Docker

```bash
# Subir banco local
docker compose up -d

# Rodar migrations
dotnet tool run dotnet-ef database update

# Rodar aplicação
dotnet run
```

Acesse o Swagger em `http://localhost:5065/swagger`.

---

## 📦 Deploy na AWS

**Pré-requisitos:** AWS CLI configurada, `dotnet-lambda` tools instalado

```bash
# Instalar lambda tools (uma vez)
dotnet tool install -g Amazon.Lambda.Tools --version 5.10.5

# Deploy
cd src/UrlShortener
dotnet-lambda deploy-function
```

As configurações de deploy estão em `aws-lambda-tools-defaults.json`.

A connection string do RDS é configurada via variável de ambiente no Lambda:

```
ConnectionStrings__Default = Host=<rds-endpoint>;Port=5432;Database=urlshortener;Username=postgres;Password=<senha>;SSL Mode=Require;Trust Server Certificate=true
```

---

## 📝 Aprendizados

- Como transformar uma Minimal API .NET 8 em uma função Lambda com **uma linha de código** (`AddAWSLambdaHosting`)
- Como provisionar um banco **Amazon RDS PostgreSQL** no free tier
- Como colocar o Lambda na **mesma VPC** do RDS para comunicação privada
- Como usar **variáveis de ambiente** no Lambda para configurações sensíveis (connection string)
- Como fazer deploy via **CLI** com `dotnet-lambda deploy-function`
