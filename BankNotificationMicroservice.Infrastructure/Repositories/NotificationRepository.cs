using BankNotificationMicroservice.Application.Interfaces.RepositoryInterfaces;
using BankNotificationMicroservice.Core.Entities;
using BankNotificationMicroservice.Infrastructure.Data;
using System;

namespace BankNotificationMicroservice.Infrastructure.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly NotificationDbContext _context;

    public NotificationRepository(NotificationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Notification notification)
    {
        await _context.Notifications.AddAsync(notification);

        await _context.SaveChangesAsync();
    }
}
