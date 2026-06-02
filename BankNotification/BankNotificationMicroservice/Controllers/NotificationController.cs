using BankNotificationMicroservice.Application.DTOs.Account;
using BankNotificationMicroservice.Application.Interfaces.ServiceInterfaces;
using BankNotificationMicroservice.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankNotificationMicroservice.Controllers;

[Route("api/accountnotification")]
[ApiController]
public class NotificationController : ControllerBase
{
    private readonly IAccountHttpClientService _accountHttpClientService;
    private readonly INotificationService _notificationService;

    public NotificationController(IAccountHttpClientService accountHttpClientService, INotificationService notificationService)
    {
        _accountHttpClientService = accountHttpClientService;
        _notificationService = notificationService;
    }

    [HttpPost("notify")]
    [AllowAnonymous]
    public async Task<IActionResult> Notify([FromBody] AccountNotificationDto dto)
    {
        var notification = new Notification
        {
            AccountId = dto.AccountId,
            Balance = dto.Balance,
            CreatedAt = DateTime.UtcNow,
            Message = $"Balance low: {dto.Balance}"
        };

        await _notificationService.AddAsync(notification);

        Console.WriteLine($"Notification saved Account {dto.AccountId}, Balance {dto.Balance}");

        return Ok();
    }
}