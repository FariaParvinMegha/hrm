using GCTL.Core.ViewModels.Employee.EmployeeListVM;

using GCTL.Service.Language;
using GCTL.Service.UserProfile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GCTL_App.Controllers.Employees
{
    [Authorize]
    public class EmployeeReportController : BaseController
    {
       
        public EmployeeReportController(ITranslateService translateService, IUserProfileService userProfileService) : base(translateService, userProfileService)
        {
           
        }


        
        [HttpPost]
        public async Task<IActionResult> GenerateIndiEmpDetailsPDF(int id)
        {
           
            return File( "application/pdf", $"Employee_{id}.pdf");
        }

       


        [HttpPost]
        public async Task<IActionResult> GenerateAllEmployeeExcel( EmployeeFilterModel filters)
        {
            try
            {
               
                var fileName = $"Employee_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                return File( "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                // return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error generating Excel report: " + ex.Message);
            }
        }


        [HttpPost]
        public async Task<IActionResult> GenerateEmployeePdfPreview(EmployeeFilterModel filters)
        {
            try
            {
              
                var fileName = $"Employee_Preview_{DateTime.Now:yyyyMMddHHmmss}.pdf";
                return File( "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error generating PDF preview: " + ex.Message);
            }
        }


    }
}
