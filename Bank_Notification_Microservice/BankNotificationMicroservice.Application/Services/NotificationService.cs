using BankNotificationMicroservice.Application.Interfaces.RepositoryInterfaces;
using BankNotificationMicroservice.Application.Interfaces.ServiceInterfaces;
using BankNotificationMicroservice.Core.Entities;
using BankNotificationMicroservice.Infrastructure.Data;

namespace BankNotificationMicroservice.Application.Services;

public class NotificationService : INotificationService
{
    private readonly NotificationDbContext _dbContext;
    private readonly INotificationRepository _notificationRepository;

    public NotificationService(NotificationDbContext dbContext, INotificationRepository notificationRepository)
    {
        _dbContext = dbContext;
        _notificationRepository = notificationRepository;
    }

    public async Task AddAsync(Notification notification)
    {
        await _notificationRepository.AddAsync(notification);
    }
}
