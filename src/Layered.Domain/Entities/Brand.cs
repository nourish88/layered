
using Juga.Abstractions.Data.AuditProperties;

namespace Layered.Domain.Entities;

public class Brand :  IHasCreateDate, IHasUpdateDate
{
    public long Id { get; set; }
    public string Name { get; set; }
}
    

