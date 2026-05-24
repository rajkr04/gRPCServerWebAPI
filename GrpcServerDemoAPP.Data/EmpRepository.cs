using GrpcServerDemoAPP.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrpcServerDemoAPP.Data
{
    public class EmpRepository : IEmpRepository
    {
        private readonly testdbContext _context;

        public EmpRepository(testdbContext context) {

            _context = context;
        }

        public async Task<List<tblEmpInfo>> GetEmplist()
        {
            var data = await _context.tblEmpInfo.ToListAsync();
            return data;
        }
    }
}
