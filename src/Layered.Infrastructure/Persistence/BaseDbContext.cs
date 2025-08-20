
using Juga.Abstractions.Client;
using Juga.Abstractions.Data.AuditLog;
using Juga.Data.AuditProperties;
using Juga.Data.Configuration;
using Juga.Data;
using Juga.DataAudit.Common;
using Layered.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Layered.Infrastructure.Persistence
{
    public class BaseDbContext(IOptions<UnitOfWorkOptions> options,
           IAuditPropertyInterceptorManager auditPropertyInterceptorManager, IUserContextProvider clientInfoProvider
           , IAuditEventCreator auditEventCreator, IAuditLogStore auditLogStore,
           DbContextOptions<BaseDbContext> dbContextOptions)
       : UnitOfWork(options, dbContextOptions, auditPropertyInterceptorManager, clientInfoProvider, auditEventCreator, auditLogStore)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BaseDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }




        public DbSet<Brand> Brands { get; set; }
        
    }


}
