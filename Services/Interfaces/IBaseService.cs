using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniApp.Data;
using MiniApp.Models;

namespace MiniApp.Services.Interfaces
{
    internal interface IBaseService<T> where T : BaseEntity
    {
        public void Create(T obj);
        public List<T> GetAll();
    }
}
