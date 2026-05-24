using GrpcServerDemoAPP.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrpcServerDemoAPP.Data
{
   
    public interface IEmpRepository
    {
        Task<List<tblEmpInfo>> GetEmplist();
    }
}
