using BankNotificationMicroservice.Core.Entities;

namespace BankNotificationMicroservice.Application.Interfaces.ServiceInterfaces;

public interface INotificationService
{
    Task AddAsync(Notification notification);
}
