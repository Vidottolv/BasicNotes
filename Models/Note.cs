namespace BasicNotes.Models
{
    public class Note
    {
        public Note() { }
        public Note(string desc)
        {
            Description = desc;
            Id = Guid.NewGuid();
        }
        public Guid Id { get; init; }
        public string? Description { get; private set; }
        public void ChangeDesc(string newDesc) 
        {
            Description = newDesc;
        }
        public void Delete()
        {
            Description = "";
        }
    }
}
