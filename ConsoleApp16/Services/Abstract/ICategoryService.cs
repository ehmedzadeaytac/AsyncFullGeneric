using ConsoleApp16.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16.Services.Abstract
{
    public interface ICategoryService
    {
        Task<Category?> GetAsync(Expression<Func<Category, bool>> filter);
        Task<List<Category>> GetListAsync(Expression<Func<Category, bool>> filter = null);
        Task<Category> AddAsync(Category entity);
        Task<Category> UpdateAsync(Category entity);
        Task<bool> DeleteAsync(Category entity);
    }
}
