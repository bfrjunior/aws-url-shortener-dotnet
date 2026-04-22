# 🔗 URL Shortener — AWS Lambda + RDS + .NET 8

Projeto de estudo prático de AWS com .NET 8, construído do zero em pair programming.  
Baseado na série: **Building Serverless .NET 8 Minimal APIs With AWS Lambda and Amazon RDS**

---

## 🎯 O que vamos construir

Um encurtador de URLs com dois endpoints:

| Método | Rota            | Descrição                                      |
|--------|-----------------|------------------------------------------------|
| POST   | `/shorten`      | Recebe uma URL longa e retorna a URL encurtada |
| GET    | `/{code}`       | Redireciona para a URL original                |

---

## 🏗️ Arquitetura

```
Postman / Browser
      │
      ▼
Function URL (Lambda)
      │
      ▼
AWS Lambda (.NET 8 Minimal API)
      │
      ▼
Amazon RDS (PostgreSQL)
```

---

## 🛠️ Stack

- **Runtime:** .NET 8
- **Linguagem:** C#
- **Banco:** Amazon RDS — PostgreSQL
- **Compute:** AWS Lambda (Minimal API via `Amazon.Lambda.AspNetCoreServer.Hosting`)
- **Região:** `sa-east-1` (São Paulo)
- **Deploy:** `dotnet lambda deploy-function` (CLI)

---

## 📦 Pacotes NuGet

```
Amazon.Lambda.AspNetCoreServer.Hosting
Npgsql.EntityFrameworkCore.PostgreSQL
```

---

## 📁 Estrutura do Projeto

```
url-shortener/
├── PROJETO.md
└── src/
    └── UrlShortener/
        ├── UrlShortener.csproj
        ├── Program.cs
        ├── Models/
        │   └── ShortenedUrl.cs
        └── appsettings.json
```

---

## 🔄 Fluxo POST /shorten

1. Validar a URL recebida
2. Gerar um código único (ex: `abc123`)
3. Salvar `{ code, longUrl }` no RDS
4. Retornar a URL encurtada completa

## 🔄 Fluxo GET /{code}

1. Buscar o código no RDS
2. Redirecionar (302) para a URL original

---

## ☁️ Infraestrutura AWS

| Recurso         | Detalhes                                      | Status |
|-----------------|-----------------------------------------------|--------|
| RDS PostgreSQL  | Free tier, t3.micro, acesso público           | ⬜     |
| Security Group  | Inbound rule porta 5432 liberada para seu IP  | ⬜     |
| Lambda Function | Runtime .NET 8, 256MB, timeout 5s             | ⬜     |
| Function URL    | Auth: NONE (acesso público)                   | ⬜     |
| IAM Role        | `AWSLambdaBasicExecutionRole`                 | ⬜     |

> ⬜ pendente · 🔄 em andamento · ✅ concluído

---

## 🚀 Passos de Deploy

```bash
# Instalar lambda tools (uma vez)
dotnet tool install -g Amazon.Lambda.Tools

# Deploy
cd src/UrlShortener
dotnet lambda deploy-function

# Prompts esperados:
# Runtime: dotnet8
# Function name: url-shortener
# IAM Role: criar novo → url-shortener-role → policy #4 (AWSLambdaBasicExecutionRole)
# Memory: 256
# Timeout: 5
# Handler: UrlShortener
```

---

## 🔐 Variáveis de Ambiente no Lambda

Configurar em Lambda → Configuration → Environment Variables:

| Chave                    | Valor                        |
|--------------------------|------------------------------|
| `ASPNETCORE_ENVIRONMENT` | `Development` (para Swagger) |
| `ConnectionStrings__Default` | connection string do RDS |

---

## 📝 Anotações

- Connection string **não** vai no `appsettings.json` em produção — usar env vars no Lambda
- Swagger só aparece em `Development` — habilitar via env var no Lambda quando necessário
- O Lambda precisa estar conectado ao RDS — configurar em Lambda → Configuration → RDS databases
