# ASCIIGraphics

Пет-проект на C# для изучения разработки консольных приложений и создания ASCII-графики.

## О проекте
Простое консольное приложение, демонстрирующее работу с выводом символов, анимацией и пользовательским вводом в терминале.

## Требования
- .NET SDK 7.0 или новее (https://dotnet.microsoft.com/download)

## Структура
- ASCIIGraphics/ — основное C# консольное приложение (ASCIIGraphics.csproj)
- ascii-graphics.slnx — решение

## Сборка и запуск
В корне репозитория выполнить (рекомендуется):

```bash
# опционально: восстановить зависимости
dotnet restore --project ASCIIGraphics/ASCIIGraphics.csproj

# опционально: собрать проект
dotnet build --project ASCIIGraphics/ASCIIGraphics.csproj

# запустить приложение
dotnet run --project ASCIIGraphics/ASCIIGraphics.csproj
```

После запуска приложение откроет консоль и покажет ASCII-графику. Следуйте подсказкам в приложении для управления (если они есть).

## Отладка и советы
- Если возникает ошибка, проверьте установленную версию .NET (`dotnet --version`) и выполните `dotnet restore`.
- Для разработки рекомендуется использовать VS Code или Visual Studio: откройте решение `ascii-graphics.slnx`.
