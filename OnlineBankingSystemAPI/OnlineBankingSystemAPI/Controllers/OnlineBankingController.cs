using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineBankingSystemAPI.Models;

namespace OnlineBankingSystemAPI.Controllers
{
    [Route("api/OnlineBanking")]
    [ApiController]
    public class OnlineBankingController : ControllerBase
    {
        private static List<APIModels> _accounts = new List<APIModels>();

        [HttpPost("register")]
        public IActionResult Register([FromBody] APIModels account)
        {
            if (_accounts.Any(a => a.Username == account.Username))
            {
                return BadRequest("Username already exists.");
            }

            account.AccountId = Guid.NewGuid();
            account.Balance = 0;

            _accounts.Add(account);

            return Ok(new
            {
                Message = "Account registered successfully",
                AccountId = account.AccountId
            });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDTO login)
        {
            var account = _accounts.FirstOrDefault(a =>
                a.Username == login.Username &&
                a.Password == login.Password);

            if (account == null)
            {
                return Unauthorized("Invalid username or password.");
            }

            return Ok(new
            {
                Message = "Login successful",
                AccountId = account.AccountId,
                Username = account.Username
            });
        }

        [HttpPost("deposit/{id}")]
        public IActionResult Deposit(Guid id, [FromBody] AmountDTO dto)
        {
            var account = _accounts.FirstOrDefault(a => a.AccountId == id);

            if (account == null)
                return NotFound("Account not found.");

            if (dto.Amount <= 0)
                return BadRequest("Invalid amount.");

            account.Balance += dto.Amount;

            return Ok(new
            {
                Message = "Deposit successful",
                NewBalance = account.Balance
            });
        }

        [HttpPost("withdraw/{id}")]
        public IActionResult Withdraw(Guid id, [FromBody] AmountDTO dto)
        {
            var account = _accounts.FirstOrDefault(a => a.AccountId == id);

            if (account == null)
                return NotFound("Account not found.");

            if (dto.Amount <= 0)
                return BadRequest("Invalid amount.");

            if (dto.Amount > account.Balance)
                return BadRequest("Insufficient balance.");

            account.Balance -= dto.Amount;

            return Ok(new
            {
                Message = "Withdrawal successful",
                NewBalance = account.Balance
            });
        }

        [HttpPost("transfer")]
        public IActionResult Transfer([FromBody] TransferDTO dto)
        {
            var sender = _accounts.FirstOrDefault(a => a.AccountId == dto.SenderId);
            var receiver = _accounts.FirstOrDefault(a => a.AccountId == dto.ReceiverId);

            if (sender == null || receiver == null)
                return NotFound("Sender or Receiver not found.");

            if (dto.Amount <= 0)
                return BadRequest("Invalid amount.");

            if (sender.Balance < dto.Amount)
                return BadRequest("Insufficient balance.");

            sender.Balance -= dto.Amount;
            receiver.Balance += dto.Amount;

            return Ok(new
            {
                Message = "Transfer successful",
                SenderBalance = sender.Balance,
                ReceiverBalance = receiver.Balance
            });
        }



    }
}
