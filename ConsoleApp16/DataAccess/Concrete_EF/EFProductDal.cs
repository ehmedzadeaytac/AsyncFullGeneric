using ConsoleApp16.Data;
using ConsoleApp16.DataAccess.Abstraction;
using ConsoleApp16.Entities;
using ConsoleApp16.Repositories.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16.DataAccess.Concrete_EF
{
    public class EFProductDal:EntityFrameworkRepositoryBase<Product,StepDBContext>,IProductDal
    {
        public EFProductDal(StepDBContext context)
            : base(context)
        {
            
        }
    }
}
