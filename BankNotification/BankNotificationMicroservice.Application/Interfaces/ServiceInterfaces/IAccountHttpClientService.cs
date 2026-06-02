using BankNotificationMicroservice.Application.DTOs.Account;

namespace BankNotificationMicroservice.Application.Interfaces.ServiceInterfaces;

public interface IAccountHttpClientService
{
    Task<AccountNotificationDto?> GetAccountByIdAsync(int accountId);
}
