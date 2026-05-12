namespace WebApplication1.Models
{
    public class ComponentTypes
    {
        public int Id { get; set; }
        public string Abbreviation { get; set; } = String.Empty;
        public string Name { get; set; } = String.Empty;
        public IEnumerable<Components> Components { get; set; } = null!;
    }
}
