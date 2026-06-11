namespace OnlineBankingSystemAPI.Models
{
    public class APIModels
    {
        public Guid AccountId { get; set; }
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public decimal Balance { get; set; }
    }
}
