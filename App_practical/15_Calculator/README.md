# ПР №5 — мониторинг ASP.NET Core, вариант 15

Розенфельд Арсений Дмитриевич, НМТ-433901.

Автономная версия калькулятора из ПР №1. Kafka, MariaDB и Jenkins не используются: они не требуются п. 3.7 методички. История операций в БД не сохраняется. Все пять сервисов работают в отдельной сети проекта `pr5-app-v15`. Старые работы не удаляются.

## 1. Visual Studio 2022 / .NET 8 SDK

Открыть `15_Calculator.sln`. В терминале из этой папки:

```powershell
dotnet restore .\15_Calculator.sln
dotnet build .\15_Calculator.sln -c Release
```

Запуск F5 или Ctrl+F5, адрес http://localhost:5015/. Метрики http://localhost:5016/metrics. Сделать несколько вычислений и затем обновить `/metrics`. Если порты заняты локально, освободить их или согласованно поменять настройки Kestrel. Docker Desktop не требуется для проверки самого приложения.

## 2. Docker Compose (локально или на сервере)

Из каталога, где `docker-compose.yml`. Linux:

```bash
cp -n .env.example .env
chmod 600 .env
nano .env
```

Указать свой стойкий пароль в `GRAFANA_ADMIN_PASSWORD` (например, случайную строку из букв и цифр). Windows: скопировать `.env.example` в `.env` через `Copy-Item .env.example .env` (только если `.env` отсутствует), отредактировать в редакторе. Не коммитить `.env`.

Перед запуском на сервере проверить, кто занимает порты 6015, 13015, 15015, 19015. Предыдущий мониторинг варианта 15 занимает 13015 и 15015. Остановить только свои старые контейнеры `metrics-prometheus-15` и `metrics-grafana-15` после подтверждения их владельца/назначения, либо выбрать другие свободные порты в `.env`. Не удалять данные и контейнеры других студентов. Jenkins и MariaDB можно оставить.

```bash
docker compose config --quiet
docker compose up -d --build
docker compose ps
docker compose logs --tail 60 web
bash scripts/demo.sh normal
bash scripts/check.sh
```

Ожидаем: Kestrel слушает 5015 и 5016; Prometheus `up{job="calculator-15"}` равен 1. Для графиков нужны запросы и минимум две успешные выборки Prometheus (интервал 10 с).

## 3. Интерфейсы

Калькулятор: http://93.88.178.186:6015/ (при запуске на кафедральном сервере и разрешённом доступе). На локальном компьютере: http://localhost:6015/ при Docker.

По умолчанию мониторинг слушает только 127.0.0.1 на сервере. С Windows PowerShell, в отдельном окне, открыть туннель:

```powershell
ssh -N -L 13015:127.0.0.1:13015 -L 15015:127.0.0.1:15015 -L 19015:127.0.0.1:19015 student@93.88.178.186
```

В PuTTY: Connection > SSH > Tunnels, Source port 13015, Destination 127.0.0.1:13015, Local, Add; повторить для 15015 и 19015, затем подключиться. Если порт изменён в `.env`, изменить и туннель.

- http://localhost:15015/targets — UP.
- http://localhost:13015/ — Grafana; admin и пароль из `.env`. Connections > Data sources > Prometheus: `http://prometheus:9090`, Save & test (если доступно) либо проверить Explore запросом `up{job="calculator-15"}`.
- http://localhost:13015/d/calculator-15-pr5/ — дашборд (Dashboards > DevOps).
- http://localhost:15015/alerts — правила.
- http://localhost:19015/ — Alertmanager.

Image Renderer не нужен для обычных панелей и скриншотов браузера; не включён, чтобы исключить старую ошибку `lookup renderer`. Не открывать интерфейсы мониторинга наружу без разрешения преподавателя.

## 4. Демонстрация графиков и оповещений

В браузере выполнить несколько арифметических операций. Для автоматических запросов к своему калькулятору:

```bash
bash scripts/demo.sh normal
bash scripts/demo.sh errors
```

Второй скрипт обращается к тестовому endpoint `/demo/error` на внутреннем порту 5016. Он намеренно возвращает HTTP 500; это не ошибка сборки. Запросы последовательные, примерно один в секунду. Подождать несколько интервалов сбора, посмотреть панель «Ошибки» и правила Prometheus. Для задержки: `bash scripts/demo.sh slow`. Срабатывание задержки зависит от доли медленных запросов за окно 5 минут. Если требуется гарантированная демонстрация критического оповещения:

```bash
docker compose stop web
```

В течение примерно 30–60 секунд правило CalculatorTargetDown перейдёт в Firing. Проверить Prometheus /alerts, Alertmanager и фактическую доставку в локальный webhook:

```bash
docker compose logs --tail 30 receiver
docker compose start web
```

После восстановления дождаться `up=1` и записи `resolved` в логах receiver. Webhook — учебный канал доставки, не email/Telegram. Никаких внешних токенов не нужно.

## 5. Отчёт

П. 3.7, с. 99–104: скриншоты appsettings.json, appsettings.Development.json, docker-compose.yml, prometheus.yml, настройки и списка источников Grafana, дашборда и редактирования каждой из трёх требуемых панелей. Дополнительно — UP, Firing, Alertmanager, лог фактического получения уведомления. Приложения: контроллер, обе конфигурации, Program.cs, docker-compose.yml, prometheus.yml; дополнительно alerts.yml.

Среднее время рассчитывается через rate(sum)/rate(count) за 5 минут, количество запросов через increase за 1 час, ошибки 5xx за 10 минут. Это осознанная адаптация выражений с. 102–103, а не дословная копия. Панель доступности добавлена для проверки.

## 6. Остановка только этой работы

`docker compose down` останавливает и удаляет контейнеры данного проекта, но сохраняет его тома. Не использовать `down -v`, `docker system prune` и массовое удаление контейнеров на общем сервере.
