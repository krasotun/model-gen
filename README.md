# ModelGen

Консольная программа, которая читает `swagger.json` и генерирует C#-код моделей: по одному `record` на каждую схему из раздела `definitions`.

## Что делает

На входе — схема из `swagger.json`:

```json
"UserResponse": {
  "required": ["id", "first_name", "login"],
  "properties": {
    "id":         { "type": "integer" },
    "first_name": { "type": "string" },
    "login":      { "type": "string" }
  }
}
```

На выходе — объявление модели:

```csharp
public record UserResponse(int Id, [property: System.Text.Json.Serialization.JsonPropertyName("first_name")] string FirstName, string Login);
```

Команда `model-gen path/to/swagger.json` сохраняет объявления поддерживаемых схем из `definitions` в `Models.cs` в текущей папке. При успешной генерации существующий файл перезаписывается.

## Условие

- **Вход и выход.** На входе — JSON-файл в формате Swagger 2.0 с диска, путь передаётся параметром командной строки. На выходе — один файл `Models.cs` со всеми моделями.
- **Типы.** Генератор переводит типы строго по спецификации и не угадывает по `description`:

  | Swagger                          | C#               |
  | -------------------------------- | ---------------- |
  | `string`                         | `string`         |
  | `object`                         | `object`         |
  | `string` + `format: date-time`   | `DateTimeOffset` |
  | `integer`                        | `int`            |
  | `number` + `"format": "integer"` | `int`            |
  | `number` без `format`            | `double`         |
  | `array` из `integer`             | `int[]`          |
  | `array` из `string`              | `string[]`       |

  Известная кривизна входа:
  - `id` в `SignUpResponse` и `CreateChatResponse` описаны как `number` без `format`, поэтому станут `double`.
  - У `user` в `last_message` у `ChatsResponse` ошибочный `format: date-time`. Генератор берёт имя типа из `$ref` и игнорирует соседние поля схемы.
  - `email` и `phone` есть в `required` у `ChatUserResponse`, но нет в `properties`. Генератор их пропустит: поля строятся только по `properties`.

- **Обязательность.** Поле из списка `required` схемы — без знака (`int Id`). Поле вне `required` — со знаком `?` (`int? Id`, `Resource? File`). Если у схемы нет `required`, все поля получают `?`.
- **Имена JSON.** Поле с подчёркиванием в имени (`first_name`) получает атрибут `[property: System.Text.Json.Serialization.JsonPropertyName("first_name")]` с исходным именем из JSON — так сгенерированная модель сохраняет snake_case-контракт на границе. Поле без подчёркиваний генерируется без атрибута.
- **Кривой вход.**
  - Имя поля, которое не переводится в PascalCase (например, `first__Name`): вся модель пропускается, в консоль выводится ворнинг, остальные модели генерируются. Открыто: если на пропущенную модель ссылается `$ref`, `Models.cs` не соберётся.
  - Нет раздела `definitions`: ошибка с сообщением, ненулевой код выхода, `Models.cs` не создаётся.

## Как устроен

1. Прочитать JSON и достать из него схемы.
2. Превратить тип поля в тип C#: по таблице из раздела «Условие».
3. Превратить имя поля: `first_name` → `FirstName` (готово, `FieldNameMapper`).
4. Собрать текст `record` и вывести.

## Запуск

Нужен .NET SDK 10.0.401 или более новый патч той же линейки (версия закреплена в `global.json`) и `make`.

```sh
git clone https://github.com/krasotun/model-gen.git
cd model-gen

# восстановить пакеты и локальные инструменты (CSharpier)
make install

# сгенерировать модели из тестовой схемы
make run SWAGGER=tests/ModelGen.Tests/Fixtures/create-chat-request.json
```

## Установка инструмента из локального пакета

Из корня репозитория выполни:

```sh
# Собрать пакет ModelGen.0.1.0.nupkg
make pack

# Установить команду в artifacts/tools
dotnet tool install ModelGen --version 0.1.0 --source ./artifacts/packages --tool-path ./artifacts/tools

# Запустить установленную команду на тестовой схеме
./artifacts/tools/model-gen tests/ModelGen.Tests/Fixtures/create-chat-request.json
```

В учебной рабочей папке полный Swagger мессенджера доступен по пути `../Sandbox/swagger.json`.

## Команды

| Команда             | Что делает                                                                  |
| ------------------- | --------------------------------------------------------------------------- |
| `make install`      | Восстанавливает NuGet-пакеты и локальные инструменты из `dotnet-tools.json` |
| `make build`        | Собирает решение; предупреждения анализаторов считаются ошибками            |
| `make test`         | Запускает тесты xUnit                                                       |
| `make test-watch`   | Перезапускает тесты при сохранении файла                                    |
| `make format`       | Форматирует код через CSharpier                                             |
| `make format-check` | Проверяет форматирование, ничего не меняя                                   |
| `make check`        | Полная проверка перед коммитом: `format-check`, `build`, `test`             |
| `make run SWAGGER=path` | Читает схему по указанному пути и записывает `Models.cs`                  |
| `make pack`         | Собирает пакет инструмента в `artifacts/packages/`                           |

Один тест по имени: `dotnet test --filter <часть имени>`.

`make check` проверяет форматирование исходников и тестов, собирает решение и запускает xUnit. GitHub Actions запускает эту команду при push и pull request.

## Структура

```
src/ModelGen/              код генератора
tests/ModelGen.Tests/      тесты xUnit
Directory.Build.props      общие настройки сборки и анализаторов
Makefile                   команды разработки
```
