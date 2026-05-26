using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniApp.Data;
using MiniApp.Models;
using MiniApp.Services.Interfaces;

namespace MiniApp.Services
{
    internal class BaseService<T> : IBaseService<T> where T : BaseEntity
    {
        public static int idCount = 1;
        public void Create(T obj)
        {
            AppDbContext<T>.datas.Add(obj);
            obj.Id = idCount++;
        }
        public List<T> GetAll() 
        {
            return AppDbContext<T>.datas;
        }
       
    }
}
