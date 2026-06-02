using BankNotificationMicroservice.Core.Entities;

namespace BankNotificationMicroservice.Application.Interfaces.RepositoryInterfaces;

public interface INotificationRepository
{
    Task AddAsync(Notification notification);
}
