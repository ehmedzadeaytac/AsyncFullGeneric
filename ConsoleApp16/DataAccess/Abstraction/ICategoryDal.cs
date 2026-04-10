using ConsoleApp16.Entities;
using ConsoleApp16.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16.DataAccess.Abstraction
{
    public interface ICategoryDal:IEntityRepository<Category>
    {
    }
}
