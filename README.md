# Музыкальная библиотека

Blazor-приложение для управления исполнителями, альбомами, композициями и плейлистами.

## Что нужно установить

### Windows

- .NET SDK 9.0 или новее.
- Visual Studio 2022 с нагрузкой ASP.NET and web development или Visual Studio Code.
- Git, если проект будет открываться из репозитория.
- EF Core CLI:

```powershell
dotnet tool install --global dotnet-ef --version 9.*
```

Проверка:

```powershell
dotnet --version
dotnet ef --version
```

### macOS

- .NET SDK 9.0 или новее.
- Visual Studio Code или JetBrains Rider.
- Git.
- EF Core CLI:

```bash
dotnet tool install --global dotnet-ef --version 9.*
```

Проверка:

```bash
dotnet --version
dotnet ef --version
```


## Запуск

```powershell
dotnet restore
dotnet ef database update
dotnet run --launch-profile http
```

Адрес: `http://localhost:5259`

## Администратор

Email: `oleg@music.local`

Пароль: `Oleg123!`
