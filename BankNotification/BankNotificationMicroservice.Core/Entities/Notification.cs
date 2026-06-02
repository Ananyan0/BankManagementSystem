using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankNotificationMicroservice.Core.Entities;

public class Notification
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public decimal Balance { get; set; }
    public string Message { get; set; }
    public DateTime CreatedAt { get; set; }
}