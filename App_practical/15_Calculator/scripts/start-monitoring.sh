#!/usr/bin/env bash
set -euo pipefail

APP_CONTAINER="${APP_CONTAINER:-web-app-15-calculator-jenkins-15}"
ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT_DIR"

if [[ ! -f .env ]]; then
  echo "Не найден .env. Сначала выполните: cp .env.example .env и задайте GRAFANA_ADMIN_PASSWORD."
  exit 1
fi

if ! docker inspect "$APP_CONTAINER" >/dev/null 2>&1; then
  echo "Контейнер приложения '$APP_CONTAINER' не найден. Укажите правильное имя:"
  echo "APP_CONTAINER=ИМЯ_КОНТЕЙНЕРА ./scripts/start-monitoring.sh"
  exit 1
fi

if ! docker network inspect metrics-net-15 >/dev/null 2>&1; then
  docker network create metrics-net-15 >/dev/null
  echo "Создана Docker-сеть metrics-net-15."
fi

if ! docker inspect "$APP_CONTAINER" --format '{{json .NetworkSettings.Networks}}' | grep -q '"metrics-net-15"'; then
  docker network connect metrics-net-15 "$APP_CONTAINER"
  echo "Контейнер $APP_CONTAINER подключён к metrics-net-15 без перезапуска."
else
  echo "Контейнер $APP_CONTAINER уже подключён к metrics-net-15."
fi

docker compose -f docker-compose.monitoring.yml config >/dev/null
docker compose -f docker-compose.monitoring.yml up -d

echo
echo "Мониторинг запущен."
echo "Prometheus: http://93.88.178.186:15015"
echo "Grafana:    http://93.88.178.186:13015"
echo "Проверьте цель: http://93.88.178.186:15015/targets"
