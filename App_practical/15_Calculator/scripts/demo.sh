#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
mode=${1:-normal}
case "$mode" in
  normal) path='http://web:5015/'; count=25 ;;
  errors) path='http://web:5016/demo/error'; count=90 ;;
  slow) path='http://web:5016/demo/slow'; count=70 ;;
  *) echo 'Usage: bash scripts/demo.sh normal|errors|slow'; exit 2 ;;
esac
# Только собственный контейнер, последовательные запросы с паузой.
docker compose exec -T prometheus sh -c 'i=0; while [ "$i" -lt "$2" ]; do wget -T 5 -qO /dev/null "$1" || true; i=$((i+1)); sleep 1; done; echo "Requests attempted: $i"' sh "$path" "$count"
