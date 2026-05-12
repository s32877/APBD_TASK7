namespace WebApplication1.Models
{
    public class ComponentManufactorers
    {
        public int Id { get; set; }
        public string Abbreviation { get; set; } = String.Empty;
        public string FullName { get; set; } = String.Empty;
        public DateOnly FoundationDate { get; set; }
        public IEnumerable<Components> Components { get; set; } = [];
    }
}
