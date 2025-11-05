using BasicNotes.Data;
using BasicNotes.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicNotes.Routes
{
    public static class NotesRoute
    {
        public static void NotesRoutes(this WebApplication app)
        {
            var route = app.MapGroup("note");
            
            route.MapGet("", 
                async (NotesContext context) =>
                {
                    var notes = await context.Notes.ToListAsync();
                    return Results.Ok(notes);
                });

            route.MapPost("", 
                async (NoteRequest req, NotesContext context) =>
                {
                    var note = new Note(req.description);
                    await context.AddAsync(note);
                    await context.SaveChangesAsync();
                });     
            
            route.MapPut("{id:guid}", 
                async (Guid id, NoteRequest req, NotesContext context) => 
                {
                    var note = await context.Notes.FirstOrDefaultAsync(x => x.Id == id);
                    if (note == null)
                        return Results.NotFound();

                    note.ChangeDesc(req.description);
                    await context.SaveChangesAsync();

                    return Results.Ok(note);
                });

            route.MapDelete("{id:guid}",
                async (Guid id, NotesContext context) =>
                {
                    var note = await context.Notes.FirstOrDefaultAsync(x => x.Id == id);
                    if (note == null)
                        return Results.NotFound();

                    note.Delete();
                    await context.SaveChangesAsync();

                    return Results.Ok(note);
                });
        }
    }
}
