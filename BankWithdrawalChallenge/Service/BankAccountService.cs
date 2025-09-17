using System;
using BankWithdrawalChallenge.Interface;
using BankWithdrawalChallenge.Models;
using System.Data;
using Dapper;

namespace BankWithdrawalChallenge.Service
{
    public class BankAccountService : IBankAccountService
    {
        private readonly IDbConnection _dbConnection;
        private readonly IWithdrawalEventPublisher _eventPublisher;

        public BankAccountService(IDbConnection dbConnection, IWithdrawalEventPublisher eventPublisher)
        {
            _dbConnection = dbConnection;
            _eventPublisher = eventPublisher;
        }

        public async Task<string> WithdrawAsync(long accountId, decimal amount)
        {
            var balance = await _dbConnection.QuerySingleOrDefaultAsync<decimal>(
                "SELECT balance FROM accounts WHERE id = @Id", new { Id = accountId });

            if (amount > balance)
                return "Insufficient funds for withdrawal";

            var rowsAffected = await _dbConnection.ExecuteAsync(
                "UPDATE accounts SET balance = balance - @Amount WHERE id = @Id",
                new { Amount = amount, Id = accountId });

            if (rowsAffected == 0)
                return "Withdrawal failed";

            var withdrawalEvent = new WithdrawalEvent(amount, accountId, "SUCCESSFUL");
            await _eventPublisher.PublishAsync(withdrawalEvent);

            return "Withdrawal successful";
        }
    }
}

