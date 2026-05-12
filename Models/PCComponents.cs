namespace WebApplication1.Models
{
    public class PCComponents
    {
        public int PCId { get; set; }
        public PCs PCs { get; set; } = null!;
        public string ComponentCode { get; set; } = String.Empty;
        public Components Components { get; set; } = null!;
        public int Amount { get; set; }
    }
}
