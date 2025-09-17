using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using BankWithdrawalChallenge.Interface;
using BankWithdrawalChallenge.Models;
using System;
using System.Text.Json;

namespace BankWithdrawalChallenge.Service
{
	public class SnsWithdrawalEventPublisher : IWithdrawalEventPublisher
    {
        private readonly IAmazonSimpleNotificationService _snsClient;
        private readonly IConfiguration _configuration;

        public SnsWithdrawalEventPublisher(IAmazonSimpleNotificationService snsClient, IConfiguration configuration)
        {
            _snsClient = snsClient;
            _configuration = configuration;
        }

        public async Task PublishAsync(WithdrawalEvent withdrawalEvent)
        {
            var message = JsonSerializer.Serialize(withdrawalEvent);
            var request = new PublishRequest
            {
                TopicArn = _configuration["SnsSetting:TopicArn"],
                Message = message
            };

            try
            {
                await _snsClient.PublishAsync(request);
            }
            catch (Exception exception)
            {
                var innerException = exception.InnerException ?? exception;
                Console.WriteLine($"ERROR: {JsonConvert.SerializeObject(innerException)}");
                throw;
            }
        }
    }
}

