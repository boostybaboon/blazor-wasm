# Blazor Notes

A minimal Blazor WebAssembly app demonstrating client-side development. Create, manage, and search notes/tasks that persist to browser localStorage.

## What is this?

A learning-focused notes app showcasing core Blazor WASM concepts:
- Component-based architecture
- Two-way data binding
- Service-based state management
- JavaScript interop (localStorage)
- Client-side routing
- Offline-first design

All processing happens in the browser. No backend required.

## Getting Started

**Prerequisites:** .NET 9+ SDK

```bash
# Navigate to project
cd BlazorNotes

# Restore dependencies
dotnet restore

# Run the app
dotnet run
```

Open https://localhost:5001 (or the URL shown in terminal)

## Architecture

- **State Management**: `NoteService` singleton holds all notes
- **Persistence**: JavaScript interop saves to localStorage
- **Reactivity**: Components subscribe to service events and re-render
- **Data Flow**: User → Component → Service → Storage → Event → Re-render

## Build for Production

```bash
dotnet publish -c Release
```

Output in `bin/Release/net9.0/publish/wwwroot/` - deploy to any static host.

## License

MIT
