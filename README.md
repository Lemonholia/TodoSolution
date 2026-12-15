# Todo.Core

Библиотека классов на .NET 8.0 для работы со списком задач (`Add`, `Remove`, `Find`, отметка выполнения) с сохранением и загрузкой данных в формате JSON (`Save` / `Load`).

## Подключение источника пакетов GitHub Packages

### Через консоль (`dotnet CLI`)
```bash
dotnet nuget add source "[https://nuget.pkg.github.com/Lemonholia/index.json](https://nuget.pkg.github.com/Lemonholia/index.json)" \
  --name "GitHubPackages" \
  --username "Lemonholia" \
  --password "<PERSONAL_ACCESS_TOKEN>" \
  --store-password-in-clear-text