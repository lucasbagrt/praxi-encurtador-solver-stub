# praxi-encurtador-solver-stub

Submission **stub** para o challenge [Praxi · Encurtador de URLs (Load Test)](https://github.com/lucasbagrt/praxi-encurtador-urls).

Os endpoints da API (`/shorten`, `/r/:code`, `/stats/:code`) estão stubados retornando `501 Not Implemented`. Este repo **não é uma solução real** — serve apenas para validar o pipeline de submission do Praxi (criar Submission entity, persistir UUID v7, disparar `TriggerTestsCommand`) **antes** da imagem `praxi/test-runner:latest` existir.

> **Não rode o load test contra esse repo.** O `functionality_score` será 0 por design.

## Estrutura

```
participantes/
└── lucasbagrt/        ← cópia bit-for-bit do _template do challenge
    ├── docker-compose.yml
    ├── nginx/nginx.conf
    └── api/
        ├── Dockerfile
        ├── PraxiShortener.csproj
        └── Program.cs   (501 nos 3 endpoints, 200 com "0" em contagem-codes)
```

## Por que esse repo existe

A primeira Submission do Praxi precisava de um `repo_url` válido que:
1. Satisfizesse a regex `^https://github\.com/[a-zA-Z0-9_.-]+/[a-zA-Z0-9_.-]+$`.
2. **Não colidisse** com o `template_repo_url` do challenge (a API rejeita 422 nesse caso — ver `SubmissionService.cs`).

Este repo cumpre os dois requisitos.
