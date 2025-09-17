using System;
using BankWithdrawalChallenge.Models;

namespace BankWithdrawalChallenge.Interface
{
	public interface IWithdrawalEventPublisher
	{
        Task PublishAsync(WithdrawalEvent withdrawalEvent);
    }
}

