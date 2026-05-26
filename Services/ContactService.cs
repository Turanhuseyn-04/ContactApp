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
    internal class ContactService :BaseService<Contact>, IContactService
    {
        private readonly AppDbContext<Contact> _context;
        public ContactService()
        {
            
        }
        public ContactService(AppDbContext<Contact> context)
        {
            _context = context;
        }
    }
}
