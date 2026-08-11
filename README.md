# Calendar

Desktop calendar app for Windows — plan your day, track notes, and keep everything offline.

Built with **WPF** / **.NET Framework 4.7.2**.

## Features

- Year, month, and day navigation
- Daily notes with optional time ranges
- Complete, mute, edit, and delete tasks
- Local JSON persistence (no account needed)
- Custom frameless UI with drag move and close button

## Tech stack

| Area | Choice |
| --- | --- |
| UI | WPF (XAML) |
| Platform | .NET Framework 4.7.2 |
| Icons | FontAwesome.WPF |
| Storage | `%LocalAppData%\CalendarApp\events.json` |

## Requirements

- Windows 10 or 11
- [.NET Framework 4.7.2+](https://dotnet.microsoft.com/download/dotnet-framework/net472)
- Visual Studio 2022 with **.NET desktop development** workload (recommended)

## Getting started

```bash
git clone https://github.com/davidhevn/Calendar.git
cd Calendar
```

**Visual Studio:** open `Calendar.sln` → press `F5`.

**MSBuild:**

```powershell
msbuild Calendar.sln /p:Configuration=Debug
.\Calendar\bin\Debug\Calendar.exe
```

## Usage

1. Pick a year and month on the left
2. Select a day on the calendar
3. Add a note (+ optional time) and press **+**
4. Use **⋯** on a task for Check / Mute / Edit / Delete

Accepted time formats:

- `09:00 - 10:30`
- `9:45-10:30`
- `14:00`
- leave empty for **All day**

## Project layout

```text
Calendar.sln
Calendar/
  MainWindow.xaml(.cs)   # Shell UI + interactions
  App.xaml(.cs)          # Theme, styles, bootstrap
  Models/                # CalendarEvent
  Services/              # EventStore, TimeRangeParser
  UserControls/          # Task item + menu button
packages/                # NuGet packages
```

## License

Personal and educational use.
