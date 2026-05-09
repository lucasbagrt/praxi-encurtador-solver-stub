# Submissão de `lucasbagrt` — STUB

Cópia do `participantes/_template/` do challenge `praxi-encurtador-urls` **sem implementação real**.

Os endpoints retornam `501 Not Implemented` por design. Este diretório serve só para o pipeline de submission do Praxi ter um repo válido pra apontar antes da imagem do test-runner existir.

Quando o test-runner real for construído (P1 backlog), a submissão deste repo vai gerar `functionality_score: 0` e ser marcada como `Failed` — comportamento esperado.

## Self-test (vai falhar — esperado)

```bash
docker compose up --build
curl -X POST http://localhost:9999/shorten -H "Content-Type: application/json" -d '{"url":"https://example.com"}'
# → 501
```
