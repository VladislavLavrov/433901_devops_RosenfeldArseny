#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
docker compose ps
docker compose exec -T prometheus promtool check config /etc/prometheus/prometheus.yml
docker compose exec -T prometheus wget -qO- http://web:5016/metrics | grep -E '^(# (HELP|TYPE) http_server_request_duration|http_server_request_duration_seconds_count)' | head -20 || true
docker compose exec -T prometheus wget -qO- 'http://localhost:9090/api/v1/query?query=up%7Bjob%3D%22calculator-15%22%7D'
echo
