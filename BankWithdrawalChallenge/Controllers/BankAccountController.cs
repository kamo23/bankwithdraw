using BankWithdrawalChallenge.Interface;
using Microsoft.AspNetCore.Mvc;

namespace BankWithdrawalChallenge.Controllers;

[ApiController]
[Route("bank")]
public class BankAccountController : ControllerBase
{
    private readonly IBankAccountService _bankAccountService;

    public BankAccountController(IBankAccountService bankAccountService)
    {
        _bankAccountService = bankAccountService;
    }

    [HttpPost("withdraw")]
    public async Task<IActionResult> Withdraw([FromQuery] long accountId, [FromQuery] decimal amount)
    {
        var result = await _bankAccountService.WithdrawAsync(accountId, amount);
        return Ok(result);
    }
}

