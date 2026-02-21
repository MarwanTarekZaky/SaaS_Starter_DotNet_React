
# SaaS Starter — .NET 8 API + React (Next.js 14)

Production-style starter that demonstrates **auth (JWT)**, **multi-tenant CRUD (Projects/Tasks)**, **billing webhooks (stub)**, **EF Core (PostgreSQL)**, **Redis cache**, **Docker Compose**, and **frontend app router** with protected pages.

> This repo runs locally without cloud dependencies. Swap secrets in `.env` / `.env.local` and run `docker compose up`.

## Stack
- **Backend:** .NET 8 Minimal API, EF Core (Postgres), JWT, Redis cache
- **Frontend:** Next.js 14 (app router, TypeScript, Tailwind-ready)
- **Ops:** Docker Compose (API + Postgres + Redis + Frontend), GitHub Actions CI stub

## Quick start
```bash
# 1) copy env templates
cp .env.example .env
cp frontend/.env.local.example frontend/.env.local

# 2) run stack
docker compose up --build -d

# 3) open frontend
# http://localhost:3000
# API Swagger (basic): http://localhost:8088/swagger
```

## Default tenant bootstrap
- First `POST /auth/register` creates **Tenant** + **Owner** user.
- Subsequent registrations join by `tenantCode` if provided.

## API snippets
- `POST /auth/register { email, password, name, tenantCode? }`
- `POST /auth/login { email, password }` → httpOnly cookie `access_token`
- `GET /projects` (auth) — list projects; `POST /projects { name }`
- `GET /tasks?projectId=...` — `POST /tasks` / `PATCH /tasks/{id}` / `DELETE /tasks/{id}`
- `POST /billing/webhook` — stub handler

## Notes
- Tokens are issued as **httpOnly cookies** for the browser client; also accepted via `Authorization: Bearer` for API tools.
- Replace the billing stub with Stripe .NET SDK later; Webhook signature verification hook is included.
