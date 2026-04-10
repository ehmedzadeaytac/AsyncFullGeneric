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
    public class EFCategoryDal:EntityFrameworkRepositoryBase<Category,StepDBContext>,ICategoryDal
    {
        public EFCategoryDal(StepDBContext context)
            : base(context)
        {

        }
    }
}
