using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuisnessLogicLayer.RabbitMQ
{
    public record ProductNameUpdateMessage(Guid ProductId,string ProductName);
}
