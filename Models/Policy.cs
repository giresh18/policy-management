namespace DotNetApp.Models
{
    public class Policy
    {
        public int Id {get; set;}
        public string? PolicyCode {get; set;}
        public string? PolicyName {get; set;}
        public string? Description {get; set;}
        public decimal PremiumAmount {get;set;}
        public bool IsActive { get; set;}
    }
}