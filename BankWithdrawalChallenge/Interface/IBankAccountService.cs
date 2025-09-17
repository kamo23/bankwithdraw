using System;
namespace BankWithdrawalChallenge.Interface
{
	public interface IBankAccountService
    {
        Task<string> WithdrawAsync(long accountId, decimal amount);
    }
}

