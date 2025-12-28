using System.Text.Json;
using BlazorNotes.Models;
using Microsoft.JSInterop;

namespace BlazorNotes.Services;

/// <summary>
/// Handles persistence of notes to browser localStorage.
/// Single source of truth for note data.
/// </summary>
public class NoteService : IAsyncDisposable
{
    private const string StorageKey = "blazor_notes";
    private List<Note> _notes = new();
    private int _nextId = 1;
    private readonly IJSRuntime _jsRuntime;
    private IJSObjectReference? _module;
    
    public event Action? OnNotesChanged;

    public NoteService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task InitializeAsync()
    {
        try
        {
            _module = await _jsRuntime.InvokeAsync<IJSObjectReference>("import", "./Services/storage.js");
            var json = await _module.InvokeAsync<string>("getFromLocalStorage", StorageKey);
            
            if (!string.IsNullOrEmpty(json))
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                _notes = JsonSerializer.Deserialize<List<Note>>(json, options) ?? new();
                _nextId = _notes.Count > 0 ? _notes.Max(n => n.Id) + 1 : 1;
            }
            else
            {
                // Initialize with sample data
                _notes = new List<Note>
                {
                    new Note 
                    { 
                        Id = 1,
                        Title = "Welcome to Blazor Notes",
                        Content = "This is a sample note to get you started. Click 'Edit' to modify it or 'Delete' to remove it.",
                        CreatedAt = DateTime.Now,
                        ModifiedAt = DateTime.Now,
                        IsCompleted = false,
                        IsArchived = false
                    }
                };
                _nextId = 2;
                await SaveAsync();
            }
        }
        catch
        {
            // Fallback if localStorage is unavailable
            _notes = new List<Note>
            {
                new Note 
                { 
                    Id = 1,
                    Title = "Welcome to Blazor Notes",
                    Content = "This is a sample note. Your data will be saved to localStorage when available.",
                    CreatedAt = DateTime.Now,
                    ModifiedAt = DateTime.Now,
                    IsCompleted = false,
                    IsArchived = false
                }
            };
            _nextId = 2;
        }
    }

    public List<Note> GetAllNotes() => _notes;

    public List<Note> GetActiveNotes() => _notes
        .Where(n => !n.IsArchived && !n.IsCompleted)
        .OrderByDescending(n => n.ModifiedAt)
        .ToList();

    public List<Note> GetCompletedNotes() => _notes
        .Where(n => n.IsCompleted && !n.IsArchived)
        .OrderByDescending(n => n.ModifiedAt)
        .ToList();

    public List<Note> GetArchivedNotes() => _notes
        .Where(n => n.IsArchived)
        .OrderByDescending(n => n.ModifiedAt)
        .ToList();

    public Note? GetNoteById(int id) => _notes.FirstOrDefault(n => n.Id == id);

    public void AddNote(string title, string content)
    {
        var note = new Note
        {
            Id = _nextId++,
            Title = title,
            Content = content,
            CreatedAt = DateTime.Now,
            ModifiedAt = DateTime.Now,
            IsCompleted = false,
            IsArchived = false
        };
        
        _notes.Add(note);
        NotifyChange();
    }

    public void UpdateNote(int id, string title, string content)
    {
        var note = GetNoteById(id);
        if (note != null)
        {
            note.Title = title;
            note.Content = content;
            note.ModifiedAt = DateTime.Now;
            NotifyChange();
        }
    }

    public void DeleteNote(int id)
    {
        _notes.RemoveAll(n => n.Id == id);
        NotifyChange();
    }

    public void ToggleComplete(int id)
    {
        var note = GetNoteById(id);
        if (note != null)
        {
            note.IsCompleted = !note.IsCompleted;
            note.ModifiedAt = DateTime.Now;
            NotifyChange();
        }
    }

    public void ArchiveNote(int id)
    {
        var note = GetNoteById(id);
        if (note != null)
        {
            note.IsArchived = true;
            note.ModifiedAt = DateTime.Now;
            NotifyChange();
        }
    }

    public void UnarchiveNote(int id)
    {
        var note = GetNoteById(id);
        if (note != null)
        {
            note.IsArchived = false;
            note.ModifiedAt = DateTime.Now;
            NotifyChange();
        }
    }

    public List<Note> SearchNotes(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return GetActiveNotes();

        var lowerQuery = query.ToLower();
        return _notes
            .Where(n => !n.IsArchived && 
                       (n.Title.ToLower().Contains(lowerQuery) || 
                        n.Content.ToLower().Contains(lowerQuery)))
            .OrderByDescending(n => n.ModifiedAt)
            .ToList();
    }

    private void NotifyChange()
    {
        SaveAsync().ContinueWith(_ => OnNotesChanged?.Invoke());
    }

    private async Task SaveAsync()
    {
        try
        {
            if (_module != null)
            {
                var json = JsonSerializer.Serialize(_notes);
                await _module.InvokeVoidAsync("saveToLocalStorage", StorageKey, json);
            }
        }
        catch
        {
            // Silently fail if localStorage is unavailable
        }
    }

    async ValueTask IAsyncDisposable.DisposeAsync()
    {
        if (_module is not null)
        {
            try
            {
                await _module.DisposeAsync();
            }
            catch { }
        }
    }
}
