using BasicNotes.Models;
using Microsoft.EntityFrameworkCore;
namespace BasicNotes.Data
{
    public class NotesContext : DbContext
    {
        public DbSet<Note> Notes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=notes.sqlite");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
