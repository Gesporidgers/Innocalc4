# Innocalc4

![.Net](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white) ![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white)  ![LaTeX](https://img.shields.io/badge/latex-%23008080.svg?style=for-the-badge&logo=latex&logoColor=white)

Приложение `Innocalc4` — это WinUI 3 десктопное приложение для расчёта параметров испарителя и генерации отчётного PDF.

## Обзор

- Основной проект: `Innocalc4/Innocalc4.csproj`
- Технология: .NET 8, WinUI 3, Windows App SDK
- Цель: рассчитать параметры теплообменного испарителя и показать результаты
- Дополнительный функционал: построение графика, генерация PDF-отчёта через LaTeX
- Тесты: `UnitTestApp1/UnitTestApp1.csproj`

## Что делает проект

Пользователь вводит исходные данные:
- температура воды
- температура кипения и конденсации
- мощность испарителя
- давление кипения
- расход охлаждающей воды
- параметры трубного пучка и материала
- хладагент

После нажатия `Рассчитать` приложение вычисляет:
- длину испарителя по трубам
- общее число труб в аппарате
- диаметр трубной решётки
- гидравлические сопротивления
- количество перегородок и расстояние между ними

Также открывается окно построения графика и доступен генератор PDF через LaTeX.

## Структура проекта

- `Innocalc4/` — основной проект приложения
  - `App.xaml`, `App.xaml.cs` — запуск приложения, главное окно
  - `UI/MainWindow.xaml`, `UI/MainWindow.xaml.cs` — главный интерфейс
  - `UI/PlotWindow.xaml`, `UI/PlotWindow.xaml.cs` — окно графика
  - `UI/GeneratorWindow.xaml`, `UI/GeneratorWindow.xaml.cs` — окно генерации PDF
  - `MainVM.cs` — ViewModel главного окна, связывает UI и расчётную логику
  - `Calc.cs` — базовые расчётные формулы
  - `PlotVM.cs` — подготовка данных для графика и вычисление точки пересечения функций
  - `Utility/` — вспомогательные классы
    - `BindHelper.cs` — базовый класс для реализации `INotifyPropertyChanged`
    - `Material.cs`, `Frehon.cs` — коллекции материалов и хладагентов
    - `CSVSwriter.cs` — экспорт данных в CSV для отладки графиков
  - `Converters/` — `IValueConverter` для привязки значений в UI
  - `TexGenerator/` — шаблоны и DLL для работы с LaTeX

- `UnitTestApp1/` — проект с тестами, проверяющими расчёты `Calc`

## Зависимости

- `Microsoft.UI.Xaml` — WinUI 3
- `Microsoft.WindowsAppSDK`
- `SharpProp` — физические свойства хладагента
- `LiveChartsCore.SkiaSharpView.WinUI` — графики
- `MathNet.Numerics` — численные методы и поиск корней
- `CsvHelper` — экспорт данных (сейчас используется только частично)

## Сборка и запуск

### Требования

- Windows 10 или выше
- .NET 8 SDK
- ![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91.svg?style=for-the-badge&logo=visual-studio&logoColor=white) 2022/2026 с поддержкой WinUI 3 и C#
- `xelatex` в PATH, если нужно компилировать PDF через окно генератора

### Быстрая сборка

1. Откройте `Innocalc4.slnx` в Visual Studio
2. Убедитесь, что выбран проект `Innocalc4` как стартовый
3. Соберите решение
4. Запустите приложение

### Запуск тестов

Откройте `UnitTestApp1` и выполните тесты MSTest.

## Важные места для изменения

### UI
- `UI/MainWindow.xaml` — макет главного окна
- `UI/GeneratorWindow.xaml` — настройки генерации PDF
- `UI/PlotWindow.xaml` — визуализация графика

### ViewModel и логика
- `MainVM.cs` — основная логика работы приложения, привязка данных, запуск расчётов
- `Calc.cs` — математические формулы
- `PlotVM.cs` — расчёты для графика

### Данные материалов и хладагентов
- `Utility/Material.cs` — список материалов и их теплопроводность
- `Utility/Frehon.cs` — список хладагентов и их индексы `SharpProp`

### LaTeX-генерация
- `UI/GeneratorWindow.xaml.cs` — проверка доступности `xelatex`, компиляция и сохранение PDF
- `TexGenerator/` — шаблоны LaTeX и вспомогательные файлы
- `Innocalc4.csproj` подключает `TexGenerator.dll` и копирует файлы шаблонов в выходную папку

## Особенности и важные замечания

- `MainWindow` при старте загружает `TexGenerator.dll` из папки `TexGenerator` в рабочем каталоге.
- Кнопка `Создать PDF` открывает окно генератора, но для успешной компиляции нужен внешний `xelatex`.
- `MainVM.DoCalculation()` выполняет большую часть вычислений в UI-потоке, но при создании данных для LaTeX использует `Task.Run`.
- `PlotVM` использует `MathNet` для поиска корня функции и экспортирует временные данные в CSV через `CSVexporter`.
- Существует `UnitTestApp1`, где проверяются ключевые методы `Calc`.

## Рекомендации для поддерживающих

- Для тестирования логики расчётов добавляйте покрытие в `UnitTestApp1`
- Если нужно расширить список хладагентов или материалов, обновите `Utility/Frehon.cs` и `Utility/Material.cs`
- Для изменения PDF-шаблона редактируйте файлы в `TexGenerator/`
- Проверяйте наличие `xelatex` при отладке генератора PDF
- Не забудьте сохранить локали и кодировки: проект работает с русским интерфейсом

## Дополнительно

Если хотите разделить UI и расчёты ещё больше, вынесите `Calc` и `PlotVM` в отдельную библиотеку, а `MainVM` сделайте максимально «тонким».
