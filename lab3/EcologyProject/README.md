# Лабораторная работа №3. Крупный ООП-проект

**Предметная область:** Экология и моделирование экосистемы.

Проект на C# (`EcologyProject` и тестовый проект `EcologyProject.Tests`), моделирующий экосистему, природные зоны и водоёмы, организмы (растения, грибы, животные различных классов и видов), климат и погоду, уровень загрязнения и промышленные объекты (заводы), охраняемые природные территории, охоту и консольное меню. Решение состоит из проектов `EcologyProject` (основной код) и `EcologyProject.Tests` (модульные тесты).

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
| `UI` | Консольное меню (`MenuUI`) |
| `EcologyProject.Tests` | Модульные тесты и конфигурация запуска/покрытия[cite: 1, 3, 4, 5, 6, 7, 20, 21, 22, 23, 24, 25, 26, 27, 51, 52, 64, 65, 66, 67]

## Описание классов

Формат строки: `Класс | поля | методы | ассоциации (связанные классы)`.

> Поля — это поля класса и автосвойства (вычисляемые свойства и константы не считаются). Методы — объявленные методы, без конструкторов. Ассоциации — классы проекта, которые входят в класс как тип поля, свойства или параметра метода/конструктора (наследование не считается). Для всех присланных исходных файлов приведены точные счётчики; для остальных классов из архива значения не указаны, так как их исходный код не был передан.

| Класс | Поля | Методы | Ассоциации (связанные классы) |
| ----- | ---- | ------ | ----------------------------- |
| Algae | 0 | 0 | — |
| Amphibian | 0 | 0 | — |
| Animal | 4 | 6 | NaturalArea, Organism |
| AquaticPlant | 0 | 0 | — |
| AreaClimate | 6 | 1 | — |
| Bear | 0 | 0 | — |
| Beaver | 0 | 0 | — |
| Bird | 1 | 0 | — |
| Crayfish | 0 | 0 | — |
| Crustacean | 0 | 0 | — |
| Deer | 0 | 0 | — |
| Duck | 0 | 0 | — |
| Eagle | 0 | 0 | — |
| Ecosystem | 3 | 14 | Animal, AreaClimate, Factory, NaturalArea, Organism, OrganismCatalog, ProtectedArea, TodayWeather |
| EdibleMushroom | 0 | 0 | — |
| Factory | 4 | 3 | NaturalArea |
| Fish | 1 | 0 | — |
| Flower | 0 | 0 | — |
| Forest | 0 | 0 | — |
| Fox | 0 | 0 | — |
| Frog | 0 | 0 | — |
| Grass | 0 | 0 | — |
| Hunter | 2 | 1 | Ecosystem, NaturalArea, Organism |
| Insect | 0 | 0 | — |
| Lake | 0 | 0 | — |
| Mammal | 1 | 0 | — |
| MenuUI | 0 | 7 | Ecosystem, Hunter, NaturalArea, ProtectedArea |
| Mollusk | 0 | 0 | — |
| Mountain | 0 | 0 | — |
| Mushroom | 0 | 0 | — |
| NaturalArea | 11 | 6 | AreaClimate, Organism, PollutionLevel, TodayWeather |
| NatureReserve | 0 | 1 | — |
| Octopus | 0 | 0 | — |
| Organism | 4 | 2 | — |
| OrganismCatalog | 0 | 10 | — |
| Owl | 0 | 0 | — |
| Pike | 0 | 0 | — |
| Plains | 0 | 0 | — |
| Plant | 0 | 0 | — |
| PollutionLevel | 1 | 5 | — |
| Program | | | |
| ProtectedArea | 2 | 3 | NaturalArea |
| Reptile | 0 | 0 | — |
| River | 0 | 0 | — |
| Sea | 0 | 0 | — |
| Shark | 0 | 0 | — |
| Shrub | 0 | 0 | — |
| Snake | 0 | 0 | — |
| TodayWeather | 3 | 1 | AreaClimate |
| Tree | 0 | 0 | — |
| Trout | 0 | 0 | — |
| WildlifeSanctuary | 1 | 1 | — |
| Wolf | 0 | 0 | — |
| Woodpecker | 0 | 0 | — [cite: 1, 3, 4, 5, 6, 7, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66, 67]

### Наследование

| Базовый класс | Производные классы |
| ------------- | ------------------ |
| `Algae` | `AquaticPlant` |
| `Amphibian` | `Frog` |
| `Animal` | `Amphibian`, `Bird`, `Crustacean`, `Fish`, `Insect`, `Mammal`, `Mollusk`, `Reptile` |
| `ArgumentException` | `EmptySanctuaryException` |
| `Bird` | `Duck`, `Eagle`, `Owl`, `Woodpecker` |
| `Crustacean` | `Crayfish` |
| `Exception` | `FactoryLocationException`, `InsufficientFoodException`, `InvalidPollutionValueException`, `InvalidProtectedAreaException`, `InvalidSimulationStepException`, `MapException`, `ObjectIsNotInTheEcosystemException`, `OrganismAlreadyDeadException`, `OrganismAlreadyExistsException`, `UnsuitableNatureAreaException`, `WrongVictimException` |
| `Fish` | `Pike`, `Shark`, `Trout` |
| `Mammal` | `Bear`, `Beaver`, `Deer`, `Fox`, `Wolf` |
| `Mollusk` | `Octopus` |
| `Mushroom` | `EdibleMushroom` |
| `NaturalArea` | `Forest`, `Lake`, `Mountain`, `Plains`, `River`, `Sea` |
| `Organism` | `Animal`, `Mushroom`, `Plant` |
| `Plant` | `Algae`, `Flower`, `Grass`, `Shrub`, `Tree` |
| `ProtectedArea` | `NatureReserve`, `WildlifeSanctuary` |
| `Reptile` | `Snake` [cite: 1, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66]

### Перечисления

Описаны в файле `Enums.cs` (в присланных файлах также используются перечисления `FactoryType`, `PollutionType`, `NaturalAreaType`, `MammalTypes`, `BirdTypes`, `FishTypes`).

### Исключения (12)

В каталоге `Exceptions` представлены следующие классы исключений:

| Исключение | Когда возникает | Где выбрасывается |
| ---------- | --------------- | ----------------- |
| `EmptySanctuaryException` | Заказник должен защищать хотя бы один вид (имя параметра передаётся в конструктор) | Конструктор `EmptySanctuaryException`, `WildlifeSanctuary` (конструктор) |
| `FactoryLocationException` | Некорректное расположение завода (передан `null` вместо `NaturalArea` или зона отсутствует в экосистеме) | `Factory` (конструктор), `Ecosystem.AddFactory` |
| `InsufficientFoodException` | Нет подходящей пищи для животного в зоне | `Animal.TryEat` |
| `InvalidPollutionValueException` | Отрицательное или не конечное (`!double.IsFinite`) значение загрязнения/множителя | `Factory.Pollute`, `PollutionLevel.Add`, `PollutionLevel.Increase`, `PollutionLevel.Decrease` |
| `InvalidProtectedAreaException` | Некорректная конфигурация охраняемой территории (пустой список защищаемых зон, пустое имя или дубликат имени без учёта регистра) | `ProtectedArea` (конструктор), `Ecosystem.AddProtectedArea` |
| `InvalidSimulationStepException` | Число шагов симуляции вне диапазона `1..36500` | `Ecosystem.AdvanceTime` |
| `MapException` | Ячейка карты уже занята | `Ecosystem.AddArea` |
| `ObjectIsNotInTheEcosystemException` | Объект/зона не принадлежит текущей экосистеме | `Ecosystem.ConnectAreas`, `Ecosystem.AddProtectedArea` |
| `OrganismAlreadyDeadException` | Организм уже мёртв | `NaturalArea.AddCreature`, `Animal.Eat`, `Animal.TryEat`, `Organism.MarkEaten` |
| `OrganismAlreadyExistsException` | Организм уже существует в данной зоне | `NaturalArea.AddCreature` |
| `UnsuitableNatureAreaException` | Природная зона не подходит для организма | `NaturalArea.AddCreature`, `Ecosystem.PopulateArea` |
| `WrongVictimException` | Охотник пытается убить неподходящее/мёртвое существо, превышен лимит добычи по виду или охота запрещена в зоне; либо животное пытается съесть неподходящую/мёртвую/себя жертву | `Hunter.Kill`, `Animal.Eat`[cite: 1, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 24, 30, 51, 65, 66]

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