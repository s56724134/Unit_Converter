# Unit Converter

A unit conversion web application built with ASP.NET Core 8.0.

## roadmap.sh

https://roadmap.sh/projects/unit-converter

## Features

- **Length Unit Conversion**: Support for metric (mm, cm, m, km) and imperial (inch, foot, yard, mile) units
- **Real-time Conversion**: JavaScript-powered frontend conversion
- **Responsive Design**: Bootstrap-based UI for all devices

## Tech Stack

- **Backend**: ASP.NET Core 8.0 (C#)
- **Frontend**: HTML5, CSS3, JavaScript, Bootstrap
- **Containerization**: Docker & Docker Compose
- **Development Environment**: VS Code Dev Container

## Supported Units

### Length Units

- **Metric**: millimeter (mm), centimeter (cm), meter (m), kilometer (km)
- **Imperial**: inch, foot, yard, mile

## Quick Start

### Using Docker Compose (Recommended)

1. Clone the repository

```bash
git clone <repository-url>
cd Unit_Converter
```

2. Start development environment

```bash
docker-compose up -d
```

3. Enter container

```bash
docker exec -it dotnet-dev bash
```

4. Run the application

```bash
cd app/UnitConverter
dotnet run
```

5. Open browser and visit: `http://localhost:5289`

### Local Development

1. Ensure .NET 8.0 SDK is installed
2. Restore packages and run:

```bash
cd app/UnitConverter
dotnet restore
dotnet run
```

## Project Structure

```
Unit_Converter/
├── app/
│   └── UnitConverter/           # Main application
│       ├── Controllers/         # MVC controllers
│       ├── Models/             # Data models
│       ├── Services/           # Business logic services
│       ├── Views/              # Razor views
│       └── wwwroot/            # Static files
├── .devcontainer/              # VS Code dev container config
├── Dockerfile                  # Docker image configuration
├── docker-compose.yml          # Docker Compose configuration
└── app.sln                     # Visual Studio solution file
```

## Development Guide

### Adding New Unit Types

1. Add conversion logic in `Services/ConvertService.cs`
2. Add corresponding ViewModel in `Models/`
3. Add corresponding Controller in `Controllers/`
4. Add corresponding view in `Views/`

### API Endpoints

- `POST /Length/ConvertLength` - Length unit conversion

## Contributing

1. Fork the project
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details
