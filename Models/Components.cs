namespace WebApplication1.Models
{
    public class Components
    {
        public string Code { get; set; }
        public string Name { get; set; } = String.Empty;
        public string Description { get; set; } = String.Empty;
        public int ComponentManufacturersId { get; set; }
        public ComponentManufactorers componentManufacturers { get; set; } = null!;
        public int ComponentTypesId { get; set; }
        public ComponentTypes componentTypes { get; set; } = null!;
        public IEnumerable<PCComponents> PcComponents { get; set; } = null!;
    }
}
