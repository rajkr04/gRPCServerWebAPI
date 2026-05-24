using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using GrpcServerDemoAPP.Data;
using GrpcServerDemoAPP.Protos;

namespace GrpcServerDemoAPP.Services
{
    public class EmpService : EmployeeService.EmployeeServiceBase
    {
        private readonly IEmpRepository _empRepository;
        
        public EmpService(IEmpRepository empRepository) {
            _empRepository = empRepository;
        }

        public override Task<EmployeeReply> GetEmployee(EmployeeRequest request, ServerCallContext context)
        {

            var data = _empRepository.GetEmplist();

            return Task.FromResult(new EmployeeReply
            {
                Message = "Hello " + request.Name
            });
        }
        public override async Task<EmployeeList> GetEmployeeList(Empty request, ServerCallContext context)
        {

            var data = await _empRepository.GetEmplist();
            if (data == null)
            {
                return new EmployeeList();
            }

            var empList = new EmployeeList();
            var empModelList = new List<EmployeeModel>();

            foreach (var emp in data)
                {
                empModelList.Add(new EmployeeModel
                {
                    Name = emp.Name,
                    PhoneNo = emp.PhoneNo,
                    Address = emp.Address
                });
            }
           return new EmployeeList
            {
                Employees = { empModelList }
            };
        }
    }
}
