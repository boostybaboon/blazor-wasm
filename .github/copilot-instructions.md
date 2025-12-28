# Blazor Notes/Tasks App - Development Guidelines

## Project Overview
A Blazor WebAssembly client-side application demonstrating key WASM principles with a Notes/Tasks management interface.

## Development Principles

### Tooling
- **Use dotnet CLI commands** to create projects, solutions, and file scaffolding
  - Use `dotnet new` for project templates
  - Use `dotnet sln` for solution management
  - Avoid manually creating/editing .csproj XML files unless absolutely necessary
  - This ensures proper project structure and dependencies

### Architecture
- **Component-based design** - All UI is organized into reusable, composable components
- **Service layer pattern** - Business logic and state management in services, not components
- **Client-side only** - No server calls; all processing happens in the browser
- **Offline-first** - All data persists to localStorage; app works without internet

### Blazor WASM Best Practices
- **Minimize bundle size** - Be intentional about dependencies; tree-shaking matters
- **Lazy loading components** - Use `@page` routing for code-splitting opportunities
- **Handle async operations** - Always show loading states; gracefully handle failures
- **Two-way binding** - Use `@bind` for form inputs; minimize manual event handling
- **Reactive rendering** - Understand when components re-render; avoid unnecessary renders
- **Dependency injection** - Register services in `Program.cs`; inject via constructor

### Performance
- Remember initial load is slower (~1-4MB WASM bundle)
- After load, all interactions are instant (no network latency)
- Virtual scrolling for large lists
- Lazy-load images
- Minimize JavaScript interop calls in tight loops

### State Management
- Use a `NoteService` as the single source of truth for notes
- Components read from the service; don't duplicate state
- Use `localStorage` for persistence
- Consider using events/callbacks for cross-component communication

### Code Organization
```
/Components       - Reusable UI components (NoteCard, NoteForm, NoteList, FilterBar)
/Pages           - Routed pages (Index, NoteDetail, Archive)
/Services        - Business logic (NoteService, StorageService)
/Models          - Data classes (Note)
/wwwroot         - Static assets
App.razor        - Root component and routing
Program.cs       - DI and app configuration
```

## Getting Started
See README.md for setup and build instructions.
