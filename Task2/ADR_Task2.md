### <a name="_b7urdng99y53"></a>**АгроТех Х - Платформа мониторинга животноводства - Диаграмма контейнеров С2:** 
### <a name="_hjk0fkfyohdk"></a>**Автор:Вячеслав Табачник**
### <a name="_uanumrh8zrui"></a>**Дата:24-08-2025**                                             |
### <a name="_qmphm5d6rvi3"></a>**Решение**

``` plantuml

@startuml
title "АгроПромХ - Свинофермы - Диаграмма контейнеров"

!include ../Lib/C4_Container.puml


' === Участники ===
System_Boundary(платформа, "АгроПром Х - Цифровая платформа - Свинофермы") {
    Container_Boundary(свиноферма_датчики, "Свеновермерские комплексы") {
        Container(система_видеонаблюдения, "Система Видеонаблюдения,", "Python", "Видеонаблюдение, сбор метрик")
        Container(управление_кормушками, "Управление кормушками", "C++", "Кормушки поилки")
        Container(датчики_оборудования, "Датчики Оборудования", "Python", "Остатки еды, кормушки, вода")
    }

    Container_Boundary(свиноферма_сервер, "Edge Сервер Свинофермы комплексы") {
         Container(farm_iot_gate, "IoT шлюз", "Node-RED", "Сбор данных с Датчиков")
         Container(video_metrics_processing, "Обработка видеометрик", "Java", "Сбор метрик из видеоряда, поведение, задавливание, кол-во")
         Container(farm_metrics_processing, "Управление метриками", "Java", "Агрегация, отправка в брокер")
         Container(farm_db, "База временных рядов", "TimescaleDB", "Данные датчиков")
    }

    Container(kafka, "Брокер сообщений", "Apache Kafka", "Шина данных")

    Container_Boundary(farm_management_data_center, "Дата центр") {
         Container(metrics_processing, "Процессинг метрик", "Kotlin", "Сохранение и пересылка")
         Container(api, "API", "C#", "API для доступа к данным")
    }

    Container_Boundary(данные, "Хранилища данных АгроПромХ") {
        ContainerDb(dwh, "Data Warehouse", "ClickHouse", "Структурированные данные")
    }

    System(mobileApp, "Мобильное приложение", "Пользовательское приложение")
 }


Person(staff, "Технолог", "Операции с оборудованием свинофермы")
System_Ext(metrics_export_api, "Third-Party API", "External API for fitness data integration")
Person(admin, "Оператор", "Анализ данных")
System_Ext(notification_gateway, "Шлюз  уведомлений", "Java", "Уведомления")

' Свеновермерские комплексы"
Rel(система_видеонаблюдения, video_metrics_processing, "Видеопоток", "WiFi")
Rel(датчики_оборудования, farm_iot_gate, "Метрики", "LoRaWAN")
Rel(farm_iot_gate, управление_кормушками, "Упр кормушками")
Rel(farm_metrics_processing, farm_iot_gate, "Упр кормушками")


' свиноферма_сервер
Rel(farm_iot_gate, farm_metrics_processing, "Пересылает метрики")
Rel(video_metrics_processing, farm_metrics_processing, "Пересылает метрики")
Rel(farm_metrics_processing, kafka, "Публикует", "Kafka Protocol")
Rel_Up(farm_metrics_processing, notification_gateway, "Экстр уведомления")

' Дата центр
Rel_Down(kafka, metrics_processing, "Получает метрики", "Kafka Protocol")
Rel(metrics_processing, dwh, "Сохраняет итоговые данные", "ETL")
Rel(metrics_processing, metrics_export_api, "Экспорт метрик")
Rel(api, dwh, "Испольует")
Rel_Right(mobileApp,api, "Испольует", "REST")

' Прочее



' === Персонал ===
Rel_Left(notification_gateway, staff, "Уведомляет")
Rel(notification_gateway, admin, "Уведомляет")


@enduml

```

Наполняем Edge Сервер Свинофермы максимальным функционалом для достаточной автономности, для гарантированной работы в случае потери связи с центральным сервером
Используем существующие наработки по функционалу временного хранения данных в Базе даггых TimescaleDb и IoT шлюза Node-RED

Минимизируем обьем взаимодейстия между центральным сервером и Edge Сервером Свинофермы путем обработки видеопотока с камер, и агрегации метрик перед отправкой

Максимально используем существующую инфраструктуру АгроПромХ в виде брокера сообщений kafka, а также хранилища данных  ClickHouse
Компромисы: Производительности Edge Серверов может не хватить при обработке текущих и будущих видеопотоков при сборе метрик


### <a name="_bjrr7veeh80c"></a>**Альтернативы**


``` plantuml
@startuml Архитектура_АгроТех_Системы_v4

!include ../Lib/C4_Container.puml

' === Участники ===
System_Boundary(платформа, "АгроПром Х - Цифровая платформа - Свиноферма") {
    Container_Boundary(свиноферма_датчики, "Свеновермерские комплексы") {
        Container(система_видеонаблюдения, "Система_Видеонаблюдения,", "Python", "Видеонаблюдение, сбор метрик")
        Container(управление_кормушками, "Управление кормушками", "C++", "Кормушки поилки")
        Container(датчики_оборудования, "Датчики Оборудования", "Python", "Остатки еды, кормушки, вода")
    }

    Container_Boundary(свиноферма_сервер, "Edge Сервер Свинофермы комплексы") {
         Container(farm_iot_gate, "IoT шлюз", "Node-RED", "Сбор данных с Датчиков")
         Container(video_metrics_processing, "Обработка видеометрик", "Java", "Сбор метрик из видеоряда, поведение, задавливание, кол-во")
         Container(farm_metrics_processing, "Управление метриками", "Java", "Агрегация, отправка в брокер")
         Container(farm_db, "База временных рядов", "TimescaleDB", "Данные датчиков")
    }

    Container(kafka, "Брокер сообщений", "Apache Kafka", "Шина данных")

    Container_Boundary(данные, "Хранилища данных АгроПромХ") {
        ContainerDb(dwh, "Data Warehouse", "ClickHouse", "Структурированные данные")
    }

    System(mobileApp, "Мобильное приложение", "Пользовательское приложение")

    Container_Boundary(farm_management_data_center, "Дата центр") {
         Container(api, "API", "C#", "API для доступа к данным")
    }
 }


Person(staff, "Технолог", "Операции с оборудованием свинофермы")
System_Ext(metrics_export_api, "Third-Party API", "External API for fitness data integration")
Person(admin, "Оператор", "Анализ данных")
System_Ext(notification_gateway, "Шлюз  уведомлений", "Java", "Уведомления")

' Свеновермерские комплексы"
Rel(система_видеонаблюдения, video_metrics_processing, "Видеопоток", "WiFi")
Rel(датчики_оборудования, farm_iot_gate, "Метрики", "LoRaWAN")
Rel(farm_iot_gate, управление_кормушками, "Упр кормушками")
Rel(farm_metrics_processing, farm_iot_gate, "Упр кормушками")

' свиноферма_сервер
Rel(farm_iot_gate, farm_metrics_processing, "Пересылает метрики")
Rel(video_metrics_processing, farm_metrics_processing, "Пересылает метрики")
Rel_Down(farm_metrics_processing, kafka, "Публикует", "Kafka Protocol")
Rel(farm_metrics_processing, notification_gateway, "Экстр уведомления")

' Дата центр
Rel_Down(kafka, dwh, "Сохраняет метрики", "ETL")
Rel(farm_metrics_processing, metrics_export_api, "Экспорт метрик")
Rel(api, dwh, "Испольует")
Rel_Right(mobileApp,api, "Испольует", "REST")

' Прочее



' === Персонал ===
Rel_Left(notification_gateway, staff, "Уведомляет")
Rel(notification_gateway, admin, "Уведомляет")


@enduml

```

Для упрощения системы, переносим функционал централизованной обработки метрик в Edge Сервер в контейнер управления метриками
Тем самым, снижая кол-во контейнеров в системе и упрощая время разработики MVP

**Недостатки, ограничения, риски:**

Отсутсвия централизрованного контейнера обработки метрик в перспективе уменьшает возможность обработки обобщенных/сагрегированных метрик/новых типов метрик в будущем
