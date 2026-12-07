#!/usr/bin/env bash
set -euo pipefail
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT_DIR"

echo "=== Состояние контейнеров мониторинга ==="
docker compose -f docker-compose.monitoring.yml ps

echo
echo "=== Проверка Prometheus ==="
curl -fsS http://127.0.0.1:15015/-/ready >/dev/null && echo "Prometheus готов."

echo
echo "=== Проверка Grafana ==="
curl -fsS http://127.0.0.1:13015/api/health
echo
