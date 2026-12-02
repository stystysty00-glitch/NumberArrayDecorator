# Декоратор для класу «Масив чисел» — Патерн проєктування «Декоратор» (Decorator, C# / .NET)

Навчальний проєкт мовою **C#**, який реалізує структурний патерн **«Декоратор» (Decorator)** для класу **`NumberArray` («Масив чисел»)** із можливістю динамічного комбінування декораторів та одночасного відображення даних **у системній консолі** й **у візуальному застосунку Windows Forms**.

Класи патерну винесені в окрему DLL-бібліотеку **`NumberArrayDecoratorLib`**, а клієнтський застосунок реалізовано на стандартних елементах **Windows Forms (`NumberArrayDecoratorApp`)** з активним вікном консолі (`OutputType = Exe`).

---

## Діаграма класів UML

![Діаграма класів патерну Декоратор](Діаграма_класів_Декоратор.png)

---

## Структура патерну (`NumberArrayDecoratorLib.dll`)

1. **`INumberArray` (`Component`)** — спільний інтерфейс для масиву чисел та всіх його обгорток (`GetNumbers()`, `FormatContent()`, `Display()`).
2. **`NumberArray` (`ConcreteComponent`)** — базовий клас «Масив чисел», що зберігає масив `double[]` та надає початкове форматування елементів.
3. **`NumberArrayDecorator` (`Decorator`)** — абстрактний базовий декоратор, який реалізує `INumberArray` і містить посилання `protected readonly INumberArray wrappedComponent`.
4. **Конкретні декоратори (`ConcreteDecorators`):**
   - **`ConsoleDisplayDecorator`** — виводить декоровані дані масиву у системну консоль (`Console.WriteLine`);
   - **`VisualDisplayDecorator`** — передає декоровані дані масиву у візуальні елементи форми (`ListBox` та `TextBox`);
   - **`SortedArrayDecorator`** — динамічно впорядковує елементи за зростанням без зміни базового масиву;
   - **`IndexedViewDecorator`** — додає поіндексний список елементів і текстову шкалу величин;
   - **`StatisticsDecorator`** — доповнює вивід розрахунком кількості, суми, середнього значення, мінімуму та максимуму.

---

## Як запустити проєкт

```bash
dotnet build NumberArrayDecorator.sln
dotnet run --project NumberArrayDecoratorApp/NumberArrayDecoratorApp.csproj
```
