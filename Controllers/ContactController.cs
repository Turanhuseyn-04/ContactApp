using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using MiniApp.Data;
using MiniApp.Models;
using MiniApp.Services;
using MiniApp.Services.Interfaces;

namespace MiniApp.Controllers
{
    internal class ContactController
    {
        public IContactService contactService = new ContactService();
        public void ExecuteCreate()
        {
            Console.WriteLine("Enter name:");
            Name:  string namestr = Console.ReadLine();
            if (string.IsNullOrEmpty(namestr))
            {
                Console.WriteLine("Input required:");
                goto Name;
            }

            Console.WriteLine("Enter surname");
            Surname: string surnamestr = Console.ReadLine();
            if (string.IsNullOrEmpty(surnamestr))
            {
                Console.WriteLine("Input required:");
                goto Surname;
            }

            Console.WriteLine("Enter phonenumber:");
            PhoneNumber: string phonenumberstr = Console.ReadLine();
            if (string.IsNullOrEmpty(phonenumberstr))
            {
                Console.WriteLine("Input required:");
                goto PhoneNumber;
            }
            if (!phonenumberstr.All(char.IsDigit))
            {
                Console.WriteLine("Wrong format, Try again:");
                goto PhoneNumber;
            }
            Contact contact = new Contact
            {
                Name = namestr,
                Surname = surnamestr,
                PhoneNumber = phonenumberstr
            };

            contactService.Create(contact);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Contact successfully created!");
            Console.ResetColor();


        }

        public void ExecuteGetAll()
        {
            contactService.GetAll();
            foreach (var item in AppDbContext<Contact>.datas)
            {
                Console.WriteLine($"{item.Id} {item.Name} {item.Surname} {item.PhoneNumber}");
            }
        }
    }
}
