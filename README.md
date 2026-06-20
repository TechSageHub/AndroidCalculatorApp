# Android Calculator App

A simple and elegant calculator app built with .NET MAUI for Android.

## Features

- Basic arithmetic operations: addition, subtraction, multiplication, division
- Percentage calculations
- Sign toggle (+/-)
- Decimal point support
- Clean, modern dark theme UI
- Error handling for division by zero

## Screenshots

*(Add screenshots here)*

## Tech Stack

- **Framework:** .NET MAUI (Multi-platform App UI)
- **Language:** C# with .NET 10
- **Target Platform:** Android (API 21+)

## Project Structure

```
SimpleCalculator/
├── App.xaml / App.xaml.cs          # Application entry point
├── AppShell.xaml / AppShell.xaml.cs # Shell navigation
├── MainPage.xaml / MainPage.xaml.cs # Main calculator UI and logic
├── MauiProgram.cs                  # MAUI program setup
├── Platforms/                      # Platform-specific code
├── Resources/                      # Icons, images, fonts
└── SimpleCalculator.csproj         # Project configuration
```

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio 2022 or later (with MAUI workload)

### Build and Run

```bash
# Restore dependencies
dotnet restore

# Build the project
dotnet build -f net10.0-android

# Run on connected Android device or emulator
dotnet run -f net10.0-android
```

## License

This project is open source and available under the [MIT License](LICENSE).
