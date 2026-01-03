using GCTL.Core.Helpers;
using GCTL.Core.Helpers.LipLmacAddress;
using GCTL.Core.Repository;

using GCTL.Data.Models;
using GCTL.Service.ActionLogAudit;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCTL.Service.BackgroundServices
{
    public class GeneratePayslipTask : IBackgroundTask, ITaskWithDate
    {
        private readonly ILogger<GeneratePayslipTask> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public GeneratePayslipTask(
            ILogger<GeneratePayslipTask> logger,
            IServiceScopeFactory scopeFactory
        )
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        public string Name => "GenerateAllPayslipsTask";
       public TimeSpan ScheduledTime => new TimeSpan(10,5, 0);

        public DateTime? RunOnDate
        {
            get
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                // Get all active organization IDs
               

                return null;
            }
        }


        public async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Starting GeneratePayslipTask for all organizations...");

            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // 🔹 Get all active organizations from PSettings
           

            var today = DateTime.Now.Day;

            

            _logger.LogInformation("GeneratePayslipTask finished for all organizations.");
        }


        private async Task ProcessOrganizationAsync(int organizationId, IServiceProvider services, CancellationToken stoppingToken)
        {
            using var scope = services.CreateScope();

          
            var employeeSalarySettingsRepository = scope.ServiceProvider.GetRequiredService<IGenericRepository<EmployeeSalarySettings>>();
            var employeeOfficeInfoRepository = scope.ServiceProvider.GetRequiredService<IGenericRepository<EmployeeOfficeInfo>>();
           
            var userInfoService = scope.ServiceProvider.GetRequiredService<IUserInfoService>();
           

            var employeeIds = await employeeOfficeInfoRepository.AllActive()
                .Where(eo => eo.OrganizationID == organizationId).Select(eo => eo.EmployeeID).ToListAsync();

            if (!employeeIds.Any())
            {
                _logger.LogWarning("No employees found for OrganizationID={OrgId}", organizationId);
                return;
            }

            var employeeSalaries = await employeeSalarySettingsRepository.AllActive()
                .Where(es => es.EmployeeID.HasValue && employeeIds.Contains(es.EmployeeID.Value)).Select(es => new { es.EmployeeID, es.Salary }).ToListAsync();

            if (!employeeSalaries.Any())
            {
                _logger.LogWarning("No salary settings found for OrganizationID={OrgId}", organizationId);
                return;
            }

          

            _logger.LogInformation("GenerateAllPayslipsTask completed for OrganizationID={OrgId}.", organizationId);
        }
    }



}
