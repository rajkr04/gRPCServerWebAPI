using Azure.Core;
using Google.Protobuf.WellKnownTypes;
using GrpcServerDemoAPP;
using GrpcServerDemoAPP.Data;
using GrpcServerDemoAPP.Protos;
using GrpcServerDemoAPP.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GrpcServerDemoAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpController : ControllerBase
    {
        private readonly EmployeeService.EmployeeServiceClient _empServiceClient;        
        public EmpController(EmployeeService.EmployeeServiceClient empServiceClient)
        {
            _empServiceClient = empServiceClient;          
        }
        [HttpGet("GetEmp")]
        public async Task<EmployeeReply> GetEmp()
        {
            var response = await _empServiceClient.GetEmployeeAsync(new EmployeeRequest { Name = "Raj" });
            return response;

        }
        [HttpGet("GetEmpList")]
        public async Task<EmployeeList> GetEmpList()
        {
            var response = await _empServiceClient.GetEmployeeListAsync(new Empty());
            return response;
        }
    }
}
