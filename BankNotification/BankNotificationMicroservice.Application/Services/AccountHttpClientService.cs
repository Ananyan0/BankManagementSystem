using BankNotificationMicroservice.Application.DTOs.Account;
using BankNotificationMicroservice.Application.Interfaces.ServiceInterfaces;
using System.Text.Json;

namespace BankNotificationMicroservice.Application.Services;

public class AccountHttpClientService : IAccountHttpClientService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AccountHttpClientService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }


    public async Task<AccountNotificationDto?> GetAccountByIdAsync(int accountId)
    {
        var client = _httpClientFactory.CreateClient("BankSystem");
        var response = await client.GetAsync($"account/accounts/{accountId}");
        if (!response.IsSuccessStatusCode) return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<AccountNotificationDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

}