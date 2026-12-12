# Лабораторная работа №3. Крупный ООП-проект

**Предметная область:** Экология и моделирование экосистемы.

Проект на C# (`EcologyProject` и тестовый проект `EcologyProject.Tests`), моделирующий экосистему, природные зоны и водоёмы, организмы (растения, грибы, животные различных классов и видов), климат и погоду, уровень загрязнения и промышленные объекты (заводы), охраняемые природные территории, охоту и консольное меню[cite: 1].

## Структура проекта

| Папка / Проект | Содержимое |
| -------------- | ---------- |
| `Climate` | Климат местности и текущая погода (`AreaClimate`, `TodayWeather`) |
| `Ecology` | Заводы и уровень загрязнения (`Factory`, `PollutionLevel`) |
| `Ecosystem` | Центральный класс экосистемы (`Ecosystem`) |
| `Exceptions` | Собственные классы исключений предметной области |
| `Hunting` | Модуль охоты (`Hunter`) |
| `NatureAreas` | Природные зоны и водоёмы (`NaturalArea`, `Forest`, `Lake`, `Mountain`, `Plains`, `River`, `Sea`) |
| `Organisms` | Базовые и конкретные классы организмов, каталог видов (`Organism`, `OrganismCatalog`, животные, растения, грибы) |
| `ProtectedAreas` | Охраняемые территории (`ProtectedArea`, `NatureReserve`, `WildlifeSanctuary`) |
| `UI` | Консольное меню (`Menu`) |
| `EcologyProject.Tests` | Модульные тесты (xUnit) и конфигурация запуска/покрытия[cite: 1]

## Описание классов

Формат строки: `Класс | поля | методы | ассоциации (связанные классы)`[cite: 2].

> Поля — это поля класса и автосвойства (вычисляемые свойства и константы не считаются). Методы — объявленные методы, без конструкторов. Ассоциации — классы проекта, которые входят в класс как тип поля, свойства или параметра метода/конструктора (наследование не считается)[cite: 2]. Точные числовые значения в столбцах «Поля», «Методы» и «Ассоциации» в текущей выгрузке не указаны, так как исходный код `.cs` не входит в метаданные архива[cite: 1].

| Класс | Поля | Методы | Ассоциации (связанные классы) |
| ----- | ---- | ------ | ----------------------------- |
| Algae | | | |
| Amphibian | | | |
| Animal | | | |
| AquaticPlant | | | |
| AreaClimate | | | |
| Bear | | | |
| Beaver | | | |
| Bird | | | |
| Crayfish | | | |
| Crustacean | | | |
| Deer | | | |
| Duck | | | |
| Eagle | | | |
| Ecosystem | | | |
| EdibleMushroom | | | |
| Factory | | | |
| Fish | | | |
| Flower | | | |
| Forest | | | |
| Fox | | | |
| Frog | | | |
| Grass | | | |
| Hunter | | | |
| Insect | | | |
| Lake | | | |
| Mammal | | | |
| Menu | | | |
| Mollusk | | | |
| Mountain | | | |
| Mushroom | | | |
| NaturalArea | | | |
| NatureReserve | | | |
| Octopus | | | |
| Organism | | | |
| OrganismCatalog | | | |
| Owl | | | |
| Pike | | | |
| Plains | | | |
| Plant | | | |
| PollutionLevel | | | |
| Program | | | |
| ProtectedArea | | | |
| Reptile | | | |
| River | | | |
| Sea | | | |
| Shark | | | |
| Shrub | | | |
| Snake | | | |
| TodayWeather | | | |
| Tree | | | |
| Trout | | | |
| WildlifeSanctuary | | | |
| Wolf | | | |
| Woodpecker | | |[cite: 1]

### Наследование

По структуре классов в директориях `NatureAreas`, `Organisms` и `ProtectedAreas` прослеживаются следующие иерархии[cite: 1]:

| Базовый класс | Производные классы |
| ------------- | ------------------ |
| `NaturalArea` | `Forest`, `Lake`, `Mountain`, `Plains`, `River`, `Sea` |
| `Organism` | `Animal`, `Plant`, `Mushroom` (и дочерние классы видов и таксонов в `Organisms`) |
| `ProtectedArea` | `NatureReserve`, `WildlifeSanctuary`[cite: 1]

### Перечисления

Описаны в файле `Enums.cs`[cite: 1].

### Исключения (12)

В каталоге `Exceptions` представлены следующие классы исключений[cite: 1]:

| Исключение | Когда возникает | Где выбрасывается |
| ---------- | --------------- | ----------------- |
| `EmptySanctuaryException` | | |
| `FactoryLocationException` | | |
| `InsufficientFoodException` | | |
| `InvalidPollutionValueException` | | |
| `InvalidProtectedAreaException` | | |
| `InvalidSimulationStepException` | | |
| `MapException` | | |
| `ObjectIsNotInTheEcosystemException` | | |
| `OrganismAlreadyDeadException` | | |
| `OrganismAlreadyExistsException` | | |
| `UnsuitableNatureAreaException` | | |
| `WrongVictimException` | |[cite: 1]

### Итоговая статистика

| Показатель | Значение | Примечание |
| ---------- | -------- | ---------- |
| Файлы `.cs` в `EcologyProject` | 66 | Подсчитано по списку файлов архива (`Program.cs`, `Enums.cs` и файлы в подпапках) |
| Собственные исключения | 12 | Файлы в `EcologyProject/Exceptions` |
| Файлы тестов в `EcologyProject.Tests` | 9 | `.cs`-файлы тестов (`AdditionalCoverageTests.cs`, `AnimalTests.cs`, `NaturalAreaTests.cs`, `OrganismTests.cs`, `PollutionTests.cs`, `ProtectedAreaAndHuntingTests.cs`, `UncoveredClassTests.cs`, `AssemblyInfo.cs`, `TestAssembly.cs`) |
| Отчёт о покрытии (`CoverageReport`) | Присутствует | Включает `index.html` и HTML-отчёты по классам[cite: 1]

## Запуск

```bash
dotnet run --project lab3/EcologyProject/EcologyProject.csproj
dotnet test lab3/EcologyProject.Tests/EcologyProject.Tests.csproj